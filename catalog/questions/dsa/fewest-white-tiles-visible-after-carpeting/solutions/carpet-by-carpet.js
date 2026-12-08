/**
 * @param {string} floor
 * @param {number} numCarpets
 * @param {number} carpetLen
 * @return {number}
 */
function minimumWhiteTiles(floor, numCarpets, carpetLen) {
    const n = floor.length;
    // best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
    let best = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) best[i + 1] = best[i] + (floor[i] === '1' ? 1 : 0);
    for (let c = 0; c < numCarpets; c++) {
        const next = new Array(n + 1).fill(0);
        for (let i = 1; i <= n; i++) {
            const white = floor[i - 1] === '1' ? 1 : 0;
            next[i] = Math.min(next[i - 1] + white, best[Math.max(0, i - carpetLen)]);
        }
        best = next;
    }
    return best[n];
}
