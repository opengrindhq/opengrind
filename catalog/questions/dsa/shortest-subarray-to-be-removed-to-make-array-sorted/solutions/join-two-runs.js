/**
 * @param {number[]} arr
 * @return {number}
 */
function findLengthOfShortestSubarray(arr) {
    const n = arr.length;
    // The sorted run that reaches the right end starts at r.
    let r = n - 1;
    while (r > 0 && arr[r - 1] <= arr[r]) r--;
    let best = r;  // removing everything before r always works
    for (let left = 0; left < r && (left === 0 || arr[left - 1] <= arr[left]); left++) {
        const last = arr[left];  // the last value kept on the left
        while (r < n && arr[r] < last) r++;
        const removed = r - left - 1;  // the values between left and r
        best = Math.min(best, removed);
    }
    return best;
}
