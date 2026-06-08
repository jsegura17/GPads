// Motor de audio del teclado de piano virtual.
// Usa la Web Audio API (soportada por el WebView de Android) para sintetizar
// notas con polifonía/multitouch y envolvente ADSR. No depende de samples.
//
// Síntesis: dos osciladores (triangle + sine una octava abajo) por nota para
// un timbre más cálido, con un filtro lowpass y envolvente para evitar clicks.

(() => {
    let ctx = null;
    let master = null;
    const active = new Map(); // pointerId -> { midi, voices:[osc], gain, filter }

    function ensureContext() {
        if (ctx) return;
        const AC = window.AudioContext || window.webkitAudioContext;
        ctx = new AC();
        master = ctx.createGain();
        master.gain.value = 0.8;
        master.connect(ctx.destination);
    }

    const midiToFreq = (m) => 440 * Math.pow(2, (m - 69) / 12);

    function startNote(pointerId, midi, velocity) {
        ensureContext();
        if (ctx.state === 'suspended') ctx.resume();
        if (active.has(pointerId)) stopNote(pointerId);

        const now = ctx.currentTime;
        const vel = Math.max(0.05, Math.min(1, velocity || 0.7));
        const freq = midiToFreq(midi);

        const gain = ctx.createGain();
        const filter = ctx.createBiquadFilter();
        filter.type = 'lowpass';
        filter.frequency.value = 1800 + vel * 3500;
        filter.Q.value = 0.6;

        const osc1 = ctx.createOscillator();
        osc1.type = 'triangle';
        osc1.frequency.value = freq;

        const osc2 = ctx.createOscillator();
        osc2.type = 'sine';
        osc2.frequency.value = freq / 2; // octava inferior, refuerza el cuerpo

        osc1.connect(filter);
        osc2.connect(filter);
        filter.connect(gain);
        gain.connect(master);

        // Envolvente ADSR (ataque rápido, sustain sostenido mientras se mantiene)
        const peak = 0.32 * vel;
        gain.gain.setValueAtTime(0.0001, now);
        gain.gain.exponentialRampToValueAtTime(peak, now + 0.012);
        gain.gain.exponentialRampToValueAtTime(peak * 0.7, now + 0.25);

        osc1.start(now);
        osc2.start(now);

        active.set(pointerId, { midi, voices: [osc1, osc2], gain });
    }

    function stopNote(pointerId) {
        const v = active.get(pointerId);
        if (!v) return;
        active.delete(pointerId);

        const now = ctx.currentTime;
        // Release suave para evitar clicks.
        v.gain.gain.cancelScheduledValues(now);
        v.gain.gain.setValueAtTime(Math.max(v.gain.gain.value, 0.0001), now);
        v.gain.gain.exponentialRampToValueAtTime(0.0001, now + 0.18);
        v.voices.forEach((osc) => osc.stop(now + 0.2));
    }

    // Conecta los listeners de puntero al contenedor del teclado.
    // Usa delegación de eventos sobre elementos con [data-midi] y setPointerCapture
    // para que cada dedo (pointerId) controle su propia nota.
    function attach(container) {
        if (!container || container.__pianoAttached) return;
        container.__pianoAttached = true;

        const keyFrom = (target) => target?.closest('[data-midi]');

        const velocityFrom = (ev, key) => {
            if (ev.pressure && ev.pressure > 0) return 0.3 + ev.pressure * 0.7;
            // Sin presión: usar la posición vertical (más abajo = más fuerte).
            const rect = key.getBoundingClientRect();
            const rel = (ev.clientY - rect.top) / rect.height;
            return 0.45 + Math.max(0, Math.min(1, rel)) * 0.55;
        };

        container.addEventListener('pointerdown', (ev) => {
            const key = keyFrom(ev.target);
            if (!key) return;
            ev.preventDefault();
            key.setPointerCapture(ev.pointerId);
            key.classList.add('pressed');
            startNote(ev.pointerId, parseInt(key.dataset.midi, 10), velocityFrom(ev, key));
        });

        const release = (ev) => {
            const v = active.get(ev.pointerId);
            stopNote(ev.pointerId);
            // Quitar el resaltado de la tecla correspondiente.
            container.querySelectorAll('.key.pressed').forEach((k) => {
                if (v && parseInt(k.dataset.midi, 10) === v.midi) k.classList.remove('pressed');
            });
        };

        container.addEventListener('pointerup', release);
        container.addEventListener('pointercancel', release);
    }

    window.gpadsPiano = {
        attach,
        setVolume(v) {
            ensureContext();
            master.gain.value = Math.max(0, Math.min(1, v));
        },
        resume() {
            ensureContext();
            if (ctx.state === 'suspended') ctx.resume();
        },
    };
})();
