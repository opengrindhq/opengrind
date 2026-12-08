function maxValue(expression) {
    const len = expression.length;
    const n = (len + 1) >> 1;
    const nums = new Array(n).fill(0);
    let ops = '';
    for (let i = 0; i < len; i++) {
        if (i % 2 === 0) nums[i >> 1] = expression.charCodeAt(i) - 48;
        else ops += expression[i];
    }
    const lo = Array.from({length: n}, () => new Array(n).fill(0));
    const hi = Array.from({length: n}, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) lo[i][i] = hi[i][i] = nums[i];
    for (let size = 2; size <= n; size++) {
        for (let i = 0; i + size <= n; i++) {
            const j = i + size - 1;
            let low = Infinity, high = -Infinity;
            for (let k = i; k < j; k++) {
                const aLo = lo[i][k], aHi = hi[i][k];
                const bLo = lo[k + 1][j], bHi = hi[k + 1][j];
                const op = ops[k];
                let c;
                if (op === '+') c = [aLo + bLo, aHi + bHi];
                else if (op === '-') c = [aLo - bHi, aHi - bLo];
                else c = [aLo * bLo, aLo * bHi, aHi * bLo, aHi * bHi];
                for (const v of c) {
                    if (v < low) low = v;
                    if (v > high) high = v;
                }
            }
            lo[i][j] = low;
            hi[i][j] = high;
        }
    }
    return hi[0][n - 1];
}
