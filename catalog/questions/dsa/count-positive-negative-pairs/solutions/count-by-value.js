/**
 * @param {number[]} arr
 * @return {number}
 */
function countPairs(arr) {
    const counts = new Map();
    for (const v of arr) counts.set(v, (counts.get(v) || 0) + 1);
    let total = 0;
    for (const [value, times] of counts) {
        if (value > 0) {
            const negatives = counts.get(-value) || 0;
            const pairs = times * negatives;
            total += pairs;
        }
    }
    return total;
}
