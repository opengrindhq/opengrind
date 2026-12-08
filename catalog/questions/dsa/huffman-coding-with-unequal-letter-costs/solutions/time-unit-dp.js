/**
 * @param {number[]} probs
 * @return {number}
 */
function minExpectedTime(probs) {
    const n = probs.length;
    const p = [...probs].sort((x, y) => y - x);
    const rest = new Array(n + 1).fill(0);
    for (let j = n - 1; j >= 0; j--) rest[j] = rest[j + 1] + p[j];
    const memo = new Map();
    const solve = (done, a, b) => {
        if (done === n && a === 0 && b === 0) return 0;
        if ((a === 0 && b === 0) || a + b > n - done) return Infinity;
        const key = `${done},${a},${b}`;
        if (memo.has(key)) return memo.get(key);
        let best = Infinity;
        for (let k = 0; k <= a; k++) {
            const leaves = a - k;
            if (done + leaves > n) continue;
            best = Math.min(best, rest[done + leaves] + solve(done + leaves, b + k, k));
        }
        memo.set(key, best);
        return best;
    };
    return Math.round(solve(0, 1, 0) * 100000) / 100000;
}
