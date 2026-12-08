function minAndMax(exp) {
    const n = (exp.length + 1) / 2;
    const low = Array.from({length: n}, () => new Array(n).fill(0));
    const high = Array.from({length: n}, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) low[i][i] = high[i][i] = Number(exp[2 * i]);
    for (let length = 2; length <= n; length++) {
        for (let i = 0; i + length - 1 < n; i++) {
            const j = i + length - 1;
            let lo = Infinity, hi = -Infinity;
            for (let k = i; k < j; k++) {
                const op = exp[2 * k + 1];
                for (const a of [low[i][k], high[i][k]]) {
                    for (const b of [low[k + 1][j], high[k + 1][j]]) {
                        const v = op === '+' ? a + b : a * b;
                        lo = Math.min(lo, v);
                        hi = Math.max(hi, v);
                    }
                }
            }
            low[i][j] = lo;
            high[i][j] = hi;
        }
    }
    return [low[0][n - 1], high[0][n - 1]];
}
