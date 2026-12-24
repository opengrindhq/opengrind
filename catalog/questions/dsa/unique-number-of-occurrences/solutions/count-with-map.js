/**
 * @param {number[]} arr
 * @return {boolean}
 */
function uniqueOccurrences(arr) {
    const counts = new Map();
    for (const value of arr) {
        const count = (counts.get(value) || 0) + 1;
        counts.set(value, count);
    }
    const distinct = new Set();
    for (const tally of counts.values()) {
        distinct.add(tally);  // a set keeps one copy, so an equal count adds nothing
    }
    return distinct.size === counts.size;
}
