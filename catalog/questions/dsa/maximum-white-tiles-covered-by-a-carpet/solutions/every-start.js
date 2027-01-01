/**
 * @param {number[][]} tiles
 * @param {number} carpetLen
 * @return {number}
 */
function maximumWhiteTiles(tiles, carpetLen) {
    let best = 0;
    for (const [start] of tiles) {
        const end = start + carpetLen - 1;
        let covered = 0;
        for (const [lo, hi] of tiles) {
            if (hi < start || lo > end) continue;
            covered += Math.min(hi, end) - Math.max(lo, start) + 1;
        }
        best = Math.max(best, covered);
    }
    return best;
}
