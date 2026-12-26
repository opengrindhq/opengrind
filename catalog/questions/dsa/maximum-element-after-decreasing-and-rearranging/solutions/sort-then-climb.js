/**
 * @param {number[]} arr
 * @return {number}
 */
function maximumElementAfterDecrementingAndRearranging(arr) {
    const values = [...arr].sort((a, b) => a - b);
    let top = 0;
    for (const x of values) {
        const limit = top + 1;
        top = Math.min(x, limit);
    }
    return top;
}
