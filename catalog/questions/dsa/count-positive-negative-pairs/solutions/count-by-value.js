/**
 * @param {number[]} arr
 * @return {number}
 */
function countPairs(arr) {
    const counts = new Map();
    for (const v of arr) counts.set(v, (counts.get(v) || 0) + 1);
    let total = 0;
    for (const [v, times] of counts) {
        if (v > 0) total += times * (counts.get(-v) || 0);
    }
    return total;
}
