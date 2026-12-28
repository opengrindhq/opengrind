/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number}
 */
function maxRemainingSum(arr, k) {
    const n = arr.length;
    // Whatever is removed, the elements that stay form one block of this length.
    const keep = n - k;
    let window = 0;
    for (let i = 0; i < keep; i++) window += arr[i];
    let best = window;
    for (let start = 1; start <= k; start++) {
        // The block moves one place right, to cover start..end.
        const end = start + keep - 1;
        const entering = arr[end];
        const leaving = arr[start - 1];
        window += entering - leaving;
        best = Math.max(best, window);
    }
    return best;
}
