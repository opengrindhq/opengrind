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
        if (a + b === 0) return done === n ? 0 : Infinity;
        const key = `${done},${a},${b}`;
        if (memo.has(key)) return memo.get(key);
        let best = Infinity;
        const room = n - done - a - b;  // each split adds one position, and n is enough
        for (let k = 0; k <= Math.min(a, room); k++) {
            // k positions split into an A child and a B child; the other a - k become symbols.
            const finished = done + a - k;
            const waiting = rest[finished]; // everyone unfinished pays for the next unit
            const later = b + k;
            const after = solve(finished, later, k);
            best = Math.min(best, waiting + after);
        }
        memo.set(key, best);
        return best;
    };
    return Math.round(solve(0, 1, 0) * 100000) / 100000;
}
