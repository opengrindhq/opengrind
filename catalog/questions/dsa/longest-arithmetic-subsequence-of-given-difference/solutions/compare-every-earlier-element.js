/**
 * @param {number[]} arr
 * @param {number} difference
 * @return {number}
 */
function longestSubsequence(arr, difference) {
    // bestEndingAt[i] is the longest chain that ends at position i.
    const bestEndingAt = [];
    let best = 0;
    for (let i = 0; i < arr.length; i++) {
        const wanted = arr[i] - difference;
        let before = 0;
        for (let j = 0; j < i; j++) {
            if (arr[j] === wanted) {
                before = Math.max(before, bestEndingAt[j]);
            }
        }
        bestEndingAt.push(before + 1);
        best = Math.max(best, before + 1);
    }
    return best;
}
