/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function maxRemainingSum(arr, k) {
    const n = arr.length;
    const keep = n - k;
    let best = 0;
    for (let fromFront = 0; fromFront <= k; fromFront++) {
        const fromBack = k - fromFront;
        const firstBack = fromFront + keep;  // the first element removed from the back
        let total = 0;
        for (let i = fromFront; i < firstBack; i++) total += arr[i];
        best = Math.max(best, total);
    }
    return best;
}
