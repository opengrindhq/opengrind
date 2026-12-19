/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function characterReplacement(s, k) {
    const n = s.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        const count = new Array(26).fill(0);
        let top = 0;
        for (let end = start; end < n; end++) {
            const c = s.charCodeAt(end) - 65;
            count[c]++;
            top = Math.max(top, count[c]);
            const size = end - start + 1;
            const changes = size - top;  // letters to change so the piece is one letter
            if (changes > k) {
                break;
            }
            best = Math.max(best, size);
        }
    }
    return best;
}
