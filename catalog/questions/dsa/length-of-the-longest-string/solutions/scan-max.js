/**
 * @param {string[]} strings
 * @return {number}
 */
function maxLength(strings) {
    let best = 0;
    for (const s of strings) {
        best = Math.max(best, s.length);
    }
    return best;
}
