/**
 * @param {number[]} arr
 * @return {number}
 */
function longestSwitchingSubarray(arr) {
    const n = arr.length;
    let best = 1;
    let left = 0;
    for (let right = 1; right < n; right++) {
        if (!(right - 2 >= left && arr[right] === arr[right - 2])) {
            left = right - 1;
        }
        const length = right - left + 1;
        best = Math.max(best, length);
    }
    return best;
}
