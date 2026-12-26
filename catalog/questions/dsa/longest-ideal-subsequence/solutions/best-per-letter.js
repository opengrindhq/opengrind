/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function longestIdealString(s, k) {
    // best[c] is the longest ideal string seen so far that ends with letter c.
    const best = new Array(26).fill(0);
    for (let i = 0; i < s.length; i++) {
        const x = s.charCodeAt(i) - 97;
        const lo = Math.max(0, x - k), hi = Math.min(25, x + k);
        let longest = 0;  // the longest string this letter can follow
        for (let c = lo; c <= hi; c++) longest = Math.max(longest, best[c]);
        best[x] = Math.max(best[x], longest + 1);
    }
    return Math.max(...best);
}
