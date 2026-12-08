/**
 * @param {string} path
 * @param {number} start
 * @param {number} goal
 * @param {number} limit
 * @return {number}
 */
function waysToReachGoal(path, start, goal, limit) {
    const MOD = 1000000007;
    const width = limit + 1;
    const shifted = (values, step) => {
        const out = new Array(width).fill(0);
        for (let p = 0; p < width; p++) {
            const q = p + step;
            if (q >= 0 && q < width) out[q] = values[p];
        }
        return out;
    };
    let count = new Array(width).fill(0);
    count[start] = 1;
    const before = { l: null, r: null };
    for (const letter of path) {
        const step = letter === 'r' ? 1 : -1;
        const gain = shifted(count, step);
        if (before[letter] !== null) {
            const old = shifted(before[letter], step);
            for (let p = 0; p < width; p++) gain[p] = (gain[p] - old[p] + MOD) % MOD;
        }
        before[letter] = count;
        count = count.map((c, p) => (c + gain[p]) % MOD);
    }
    return count[goal];
}
