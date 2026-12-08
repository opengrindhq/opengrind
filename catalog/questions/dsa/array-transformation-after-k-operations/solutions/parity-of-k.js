/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function transformAfterK(arr, k) {
    if (k === 0) return arr.slice();
    if (k % 2 === 1) {
        const mx = Math.max(...arr);
        return arr.map(x => mx - x);
    }
    const mn = Math.min(...arr);
    return arr.map(x => x - mn);
}
