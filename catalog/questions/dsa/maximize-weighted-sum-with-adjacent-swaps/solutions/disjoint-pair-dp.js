/**
 * @param {number[]} arr
 * @return {number}
 */
function maxWeightedSum(arr) {
    const n = arr.length;
    let total = 0;
    for (let i = 0; i < n; i++) total += arr[i] * (i + 1);
    // gain[k]: the largest gain from swaps among the first k values
    const gain = new Array(n + 1).fill(0);
    for (let k = 2; k <= n; k++) {
        const before = arr[k - 2], value = arr[k - 1];
        const change = before - value;  // what swapping the last two adds
        const rest = gain[k - 2];  // that swap uses both of them
        const swap = rest + Math.max(0, change);
        const leave = gain[k - 1];
        gain[k] = Math.max(leave, swap);
    }
    return total + gain[n];
}
