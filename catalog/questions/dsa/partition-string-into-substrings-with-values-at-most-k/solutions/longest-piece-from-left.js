/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function minimumPartition(s, k) {
    const n = s.length;
    let pieces = 0;
    let i = 0;
    while (i < n) {
        let value = 0;
        let j = i;
        // Grow the piece while its value stays at most k. One more digit always makes it bigger.
        while (j < n) {
            const digit = s.charCodeAt(j) - 48;
            const longer = value * 10 + digit;
            if (longer > k) break;
            value = longer;
            j++;
        }
        if (j === i) return -1; // this digit alone is above k
        pieces++;
        i = j;
    }
    return pieces;
}
