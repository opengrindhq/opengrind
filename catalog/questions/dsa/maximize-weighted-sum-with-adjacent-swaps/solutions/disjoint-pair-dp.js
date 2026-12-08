/**
 * @param {number[]} arr
 * @return {number}
 */
function maxWeightedSum(arr) {
    const n = arr.length;
    let total = 0;
    for (let i = 0; i < n; i++) total += arr[i] * (i + 1);
    const gain = new Array(n + 1).fill(0);
    for (let k = 2; k <= n; k++) {
        const swap = Math.max(0, arr[k - 2] - arr[k - 1]);
        gain[k] = Math.max(gain[k - 1], gain[k - 2] + swap);
    }
    return total + gain[n];
}
