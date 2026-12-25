/**
 * @param {number[]} arr
 * @param {number} difference
 * @return {number}
 */
function longestSubsequence(arr, difference) {
    // longestEndingAt maps each value seen to the longest chain that ends at it.
    const longestEndingAt = new Map();
    let best = 0;
    for (const x of arr) {
        const wanted = x - difference;  // the only value that can come just before x
        const before = longestEndingAt.get(wanted) ?? 0;  // 0 when it hasn't appeared yet
        const length = before + 1;
        const kept = longestEndingAt.get(x) ?? 0;  // an earlier copy of x may have a length already
        longestEndingAt.set(x, Math.max(kept, length));
        best = Math.max(best, length);
    }
    return best;
}
