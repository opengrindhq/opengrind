/**
 * @param {string} blocks
 * @param {number} k
 * @return {number}
 */
function minimumRecolors(blocks, k) {
    let whites = 0;
    for (let i = 0; i < k; i++) {
        if (blocks[i] === "W") whites++;
    }
    let best = whites;
    for (let i = k; i < blocks.length; i++) {
        const entering = blocks[i];
        const leaving = blocks[i - k];
        if (entering === "W") whites++;
        if (leaving === "W") whites--;
        best = Math.min(best, whites);
    }
    return best;
}
