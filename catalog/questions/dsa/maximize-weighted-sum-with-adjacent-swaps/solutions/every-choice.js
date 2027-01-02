/**
 * @param {number[]} arr
 * @return {number}
 */
function maxWeightedSum(arr) {
    // The largest gain from swaps among the values from index i on.
    function bestFrom(i) {
        if (i >= arr.length - 1) {
            return 0;  // one value or none: no pair to swap
        }
        const rest = bestFrom(i + 2);  // swapping i and i + 1 uses both
        const change = arr[i] - arr[i + 1];
        const swap = rest + change;
        const leave = bestFrom(i + 1);
        const best = Math.max(leave, swap);
        return best;
    }
    let total = 0;
    for (let i = 0; i < arr.length; i++) total += arr[i] * (i + 1);
    return total + bestFrom(0);
}
