/**
 * @param {number[]} arr
 * @return {boolean}
 */
function uniqueOccurrences(arr) {
    const counts = new Map();
    for (const value of arr) {
        counts.set(value, (counts.get(value) || 0) + 1);
    }
    const distinct = new Set(counts.values());
    return distinct.size === counts.size;
}
