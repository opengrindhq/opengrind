/**
 * @param {number[]} arr
 * @return {number}
 */
function longestMountain(arr) {
    const n = arr.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        let top = start;
        while (top + 1 < n && arr[top + 1] > arr[top]) {
            top++;
        }
        let end = top;
        while (end + 1 < n && arr[end + 1] < arr[end]) {
            end++;
        }
        if (top > start && end > top) {
            const length = end - start + 1;
            best = Math.max(best, length);
        }
    }
    return best;
}
