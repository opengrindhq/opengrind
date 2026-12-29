/**
 * @param {string} s
 * @return {number}
 */
function findTheLongestBalancedSubstring(s) {
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        let longest = 0; // the longest balanced piece from this start
        for (let end = start + 1; end < s.length; end += 2) {
            const length = end - start + 1;
            const half = length / 2;
            const piece = s.slice(start, end + 1);
            if (piece === '0'.repeat(half) + '1'.repeat(half)) longest = length;
        }
        best = Math.max(best, longest);
    }
    return best;
}
