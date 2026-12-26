/**
 * @param {number[]} arr
 * @return {number}
 */
function longestSwitchingSubarray(arr) {
    const n = arr.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        let end = start;
        while (end + 1 < n && (end + 1 - start < 2 || arr[end + 1] === arr[end - 1])) {
            end++;
        }
        const length = end - start + 1;
        best = Math.max(best, length);
    }
    return best;
}
