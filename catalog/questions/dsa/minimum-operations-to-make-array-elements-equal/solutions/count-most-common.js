/**
 * @param {number[]} arr
 * @return {number}
 */
function minOperations(arr) {
    const counts = new Map();
    let best = 0;
    for (const x of arr) {
        const c = (counts.get(x) || 0) + 1;
        counts.set(x, c);
        best = Math.max(best, c);
    }
    return arr.length - best;
}
