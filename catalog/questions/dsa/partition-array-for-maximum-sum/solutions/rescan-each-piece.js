/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function maxSumAfterPartitioning(arr, k) {
    const n = arr.length;
    const best = new Array(n + 1).fill(0);  // best[i]: the largest total for the first i elements
    for (let i = 1; i <= n; i++) {
        for (let length = 1; length <= Math.min(k, i); length++) {
            const start = i - length;
            // Find the piece's largest value by reading all of it again.
            let biggest = 0;
            for (let t = start; t < i; t++) {
                if (arr[t] > biggest) {
                    biggest = arr[t];
                }
            }
            const piece = length * biggest;
            const before = best[start];
            const total = before + piece;
            best[i] = Math.max(best[i], total);
        }
    }
    return best[n];
}
