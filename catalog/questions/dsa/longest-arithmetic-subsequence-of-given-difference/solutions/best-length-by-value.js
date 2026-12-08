/**
 * @param {number[]} arr
 * @param {number} difference
 * @return {number}
 */
function longestSubsequence(arr, difference) {
    const longestEndingAt = new Map();
    let best = 0;
    for (const x of arr) {
        // The chain before x ends at x - difference, if that value appeared earlier.
        const length = (longestEndingAt.get(x - difference) || 0) + 1;
        longestEndingAt.set(x, Math.max(longestEndingAt.get(x) || 0, length));
        best = Math.max(best, length);
    }
    return best;
}
