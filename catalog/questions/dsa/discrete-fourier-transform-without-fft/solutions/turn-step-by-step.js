function dft(x) {
    const n = x.length;
    const out = [];
    for (let k = 0; k < n; k++) {
        // One turn for this output: k parts of a circle cut into n, clockwise.
        const turnRe = Math.cos(-2 * Math.PI * k / n);
        const turnIm = Math.sin(-2 * Math.PI * k / n);
        let totalRe = 0;
        let totalIm = 0;
        for (let t = 0; t < n; t++) {
            let re = x[t];
            let im = 0;
            for (let i = 0; i < t; i++) {
                const oldRe = re;
                re = oldRe * turnRe - im * turnIm;
                im = oldRe * turnIm + im * turnRe;
            }
            totalRe += re;
            totalIm += im;
        }
        out.push(totalRe);
        out.push(totalIm);
    }
    return out;
}
