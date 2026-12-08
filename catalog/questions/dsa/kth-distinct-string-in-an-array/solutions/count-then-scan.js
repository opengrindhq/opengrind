/**
 * @param {string[]} arr
 * @param {number} k
 * @return {string}
 */
function kthDistinct(arr, k) {
    const counts = new Map();
    for (const word of arr) {
        counts.set(word, (counts.get(word) || 0) + 1);
    }
    let found = 0;
    for (const word of arr) {
        if (counts.get(word) === 1) {
            found++;
            if (found === k) {
                return word;
            }
        }
    }
    return "";
}
