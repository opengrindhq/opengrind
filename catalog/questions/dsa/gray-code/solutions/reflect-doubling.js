function grayCode(n) {
    const seq = [0];
    for (let bit = 0; bit < n; bit++) {
        const top = 1 << bit;
        const size = seq.length;
        for (let i = size - 1; i >= 0; i--) {
            const old = seq[i];
            const value = old | top;
            seq.push(value);
        }
    }
    return seq;
}
