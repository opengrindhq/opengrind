/**
 * @param {string} s
 * @return {number}
 */
function minSwaps(s) {
    let depth = 0, unmatched = 0;
    for (const c of s) {
        if (c === "[") {
            depth++;
        } else if (depth > 0) {
            depth--;
        } else {
            unmatched++;
        }
    }
    // One swap can fix two unmatched closing brackets, so the answer is the count halved, rounded up.
    return Math.floor((unmatched + 1) / 2);
}
