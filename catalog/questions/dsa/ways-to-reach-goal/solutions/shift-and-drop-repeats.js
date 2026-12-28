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
    let count = new Array(width).fill(0); // count[p]: distinct move lists so far that end on spot p
    count[start] = 1; // the empty move list
    // per letter: the counts just before it was last read
    const before = { l: new Array(width).fill(0), r: new Array(width).fill(0) };
    for (const letter of path) {
        const step = letter === 'r' ? 1 : -1;
        const moved = shifted(count, step); // every list so far, with this letter on the end
        const earlier = before[letter];
        const repeats = shifted(earlier, step); // the ones this letter already made last time
        const fresh = moved.map((m, p) => (m - repeats[p] + MOD) % MOD);
        before[letter] = count;
        count = count.map((c, p) => (c + fresh[p]) % MOD);
    }
    return count[goal];
}
