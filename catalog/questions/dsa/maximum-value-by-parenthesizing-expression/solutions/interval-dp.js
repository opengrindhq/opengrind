function maxValue(expression) {
    const len = expression.length;
    const n = (len + 1) >> 1;
    const nums = new Array(n).fill(0);
    let ops = '';
    for (let c = 0; c < len; c++) {
        if (c % 2 === 0) nums[c >> 1] = Number(expression[c]);
        else ops += expression[c];
    }
    const lo = Array.from({length: n}, () => new Array(n).fill(0));
    const hi = Array.from({length: n}, () => new Array(n).fill(0));
    for (let d = 0; d < n; d++) lo[d][d] = hi[d][d] = nums[d];
    for (let size = 2; size <= n; size++) {
        for (let i = 0; i + size <= n; i++) {
            const j = i + size - 1;
            let low = Infinity, high = -Infinity;
            for (let k = i; k < j; k++) {
                const aLo = lo[i][k], aHi = hi[i][k];
                const bLo = lo[k + 1][j], bHi = hi[k + 1][j];
                const op = ops[k];
                let least, most;
                if (op === '+') {
                    least = aLo + bLo;
                    most = aHi + bHi;
                } else if (op === '-') {
                    least = aLo - bHi;
                    most = aHi - bLo;
                } else {
                    const products = [aLo * bLo, aLo * bHi, aHi * bLo, aHi * bHi];
                    least = Math.min(...products);
                    most = Math.max(...products);
                }
                low = Math.min(low, least);
                high = Math.max(high, most);
            }
            lo[i][j] = low;
            hi[i][j] = high;
        }
    }
    return hi[0][n - 1];
}
