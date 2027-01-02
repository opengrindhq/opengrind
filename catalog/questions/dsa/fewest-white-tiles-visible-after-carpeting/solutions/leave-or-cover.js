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

    // Fewest visible white tiles among the first i tiles, with this many carpets for them.
    function fewest(i, carpets) {
        if (carpets * carpetLen >= i) return 0;  // enough carpet to cover them all
        if (carpets === 0) return bare[i];
        const tile = floor[i - 1] === '1' ? 1 : 0;
        let cut = 1;  // no carpet on the last tile
        const leave = fewest(i - cut, carpets) + tile;
        cut = carpetLen;  // a carpet ends on the last tile
        const cover = fewest(i - cut, carpets - 1);
        const result = Math.min(leave, cover);
        return result;
    }

    return fewest(n, numCarpets);
}
