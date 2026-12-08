/**
 * @param {number[]} arr
 * @return {number}
 */
function maximumElementAfterDecrementingAndRearranging(arr) {
    const sorted = [...arr].sort((a, b) => a - b);
    let top = 0;
    for (const x of sorted) {
        top = Math.min(x, top + 1);
    }
    return top;
}
