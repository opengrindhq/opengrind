function dft(x) {
    const n = x.length;
    const out = new Array(2 * n).fill(0);
    for (let k = 0; k < n; k++) {
        for (let t = 0; t < n; t++) {
            const parts = k * t;
            const angle = -2 * Math.PI * parts / n;
            out[2 * k] += x[t] * Math.cos(angle);
            out[2 * k + 1] += x[t] * Math.sin(angle);
        }
    }
    return out;
}
