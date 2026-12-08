/**
 * @param {number[]} arr
 * @return {number}
 */
function minSpecialSum(arr) {
    let total = 0;
    for (const x of arr) total += x;
    let prefix = 0;
    let best = Infinity;
    for (const x of arr) {
        prefix += x;
        best = Math.min(best, prefix + (total - (prefix - x)));
    }
    return best;
}
