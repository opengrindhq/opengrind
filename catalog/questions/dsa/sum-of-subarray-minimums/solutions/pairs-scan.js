/**
 * @param {number[]} arr
 * @return {number}
 */
function sumSubarrayMins(arr) {
    let total = 0;
    const n = arr.length;
    for (let start = 0; start < n; start++) {
        let lowest = arr[start];
        for (let end = start; end < n; end++) {
            lowest = Math.min(lowest, arr[end]);
            total += lowest;
        }
    }
    return total % 1000000007;
}
