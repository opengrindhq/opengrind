/**
 * @param {string} blocks
 * @param {number} k
 * @return {number}
 */
function minimumRecolors(blocks, k) {
    let best = k;
    for (let start = 0; start + k <= blocks.length; start++) {
        let whites = 0;  // every block of this window, from scratch
        for (let i = start; i < start + k; i++) {
            if (blocks[i] === "W") whites++;
        }
        best = Math.min(best, whites);
    }
    return best;
}
