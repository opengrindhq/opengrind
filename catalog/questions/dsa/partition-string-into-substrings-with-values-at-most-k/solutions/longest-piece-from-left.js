/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function minimumPartition(s, k) {
    let pieces = 0;
    let i = 0;
    while (i < s.length) {
        let value = 0;
        let j = i;
        while (j < s.length && value * 10 + (s.charCodeAt(j) - 48) <= k) {
            value = value * 10 + (s.charCodeAt(j) - 48);
            j++;
        }
        if (j === i) return -1;
        pieces++;
        i = j;
    }
    return pieces;
}
