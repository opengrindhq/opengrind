/**
 * @param {string} floor
 * @param {number} numCarpets
 * @param {number} carpetLen
 * @return {number}
 */
function minimumWhiteTiles(floor, numCarpets, carpetLen) {
    const n = floor.length;
    // bare[i]: white tiles among the first i tiles, with no carpet down.
    const bare = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) bare[i] = bare[i - 1] + (floor[i - 1] === '1' ? 1 : 0);
    // best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
    let best = bare;
    for (let carpet = 1; carpet <= numCarpets; carpet++) {
        const next = new Array(n + 1).fill(0);
        for (let i = 1; i <= n; i++) {
            const tile = floor[i - 1] === '1' ? 1 : 0;
            const leave = next[i - 1] + tile;          // no carpet on the last of the i tiles
            const start = Math.max(0, i - carpetLen);  // a carpet ends on it: the tiles before the carpet
            const cover = best[start];
            const fewest = Math.min(leave, cover);
            next[i] = fewest;
        }
        best = next;
    }
    return best[n];
}
