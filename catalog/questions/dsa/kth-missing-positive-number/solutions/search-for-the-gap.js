/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function findKthPositive(arr, k) {
    let lo = 0, hi = arr.length;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        // From 1 to value there are value numbers, and listed of them are in arr.
        const value = arr[mid];
        const listed = mid + 1;
        const missing = value - listed;
        if (missing < k) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    // Up to the answer there are k missing numbers and lo listed ones.
    const answer = k + lo;
    return answer;
}
