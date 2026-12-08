/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function maxSumAfterPartitioning(arr, k) {
    const n = arr.length;
    const best = new Array(n + 1).fill(0);  // best[i]: the largest total for the first i elements
    for (let i = 1; i <= n; i++) {
        let biggest = 0;
        // The last piece ends at i. Grow it one element to the left at a time.
        for (let length = 1; length <= Math.min(k, i); length++) {
            biggest = Math.max(biggest, arr[i - length]);
            best[i] = Math.max(best[i], best[i - length] + biggest * length);
        }
    }
    return best[n];
}
