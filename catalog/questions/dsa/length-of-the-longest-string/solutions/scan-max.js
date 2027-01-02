/**
 * @param {string[]} strings
 * @return {number}
 */
function maxLength(strings) {
    let best = 0; // no string is shorter than an empty one
    for (const s of strings) {
        const length = s.length;
        if (length > best) {
            best = length;
        }
    }
    return best;
}
