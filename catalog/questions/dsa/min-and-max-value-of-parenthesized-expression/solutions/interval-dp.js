function minAndMax(exp) {
    const n = (exp.length + 1) / 2;
    const low = Array.from({length: n}, () => new Array(n).fill(0));
    const high = Array.from({length: n}, () => new Array(n).fill(0));
    for (let d = 0; d < n; d++) low[d][d] = high[d][d] = Number(exp[2 * d]);
    for (let size = 2; size <= n; size++) {
        for (let i = 0; i + size - 1 < n; i++) {
            const j = i + size - 1;
            let least = Infinity, greatest = -Infinity;
            for (let k = i; k < j; k++) {
                const op = exp[2 * k + 1];
                const leftLow = low[i][k], leftHigh = high[i][k];
                const rightLow = low[k + 1][j], rightHigh = high[k + 1][j];
                const values = [];
                for (const a of [leftLow, leftHigh]) {
                    for (const b of [rightLow, rightHigh]) {
                        values.push(op === '+' ? a + b : a * b);
                    }
                }
                const splitLow = Math.min(...values), splitHigh = Math.max(...values);
                least = Math.min(least, splitLow);
                greatest = Math.max(greatest, splitHigh);
            }
            low[i][j] = least;
            high[i][j] = greatest;
        }
    }
    return [low[0][n - 1], high[0][n - 1]];
}
