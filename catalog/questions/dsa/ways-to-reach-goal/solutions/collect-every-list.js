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
    const lists = Array.from({ length: width }, () => new Set()); // lists[p]: every distinct move list that ends on spot p
    lists[start].add(''); // the empty move list
    for (const letter of path) {
        const step = letter === 'r' ? 1 : -1;
        const made = Array.from({ length: width }, () => new Set());
        for (let p = 0; p < width; p++) {
            const q = p + step;
            if (q < 0 || q >= width) continue; // a list that steps off the line is dropped
            for (const moves of lists[p]) made[q].add(moves + letter);
        }
        for (let p = 0; p < width; p++) {
            for (const moves of made[p]) lists[p].add(moves); // a set keeps one copy of a list made twice
        }
    }
    return lists[goal].size % MOD;
}
