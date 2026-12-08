/**
 * @param {string} s1
 * @param {string} s2
 * @return {number}
 */
function minimumDeleteSum(s1, s2) {
    const m = s1.length;
    const n = s2.length;
    // prev[j]: the most valuable common subsequence of the first i-1 letters of s1 and the first j letters of s2
    let prev = new Array(n + 1).fill(0);
    let total = 0;
    for (const c of s1 + s2) total += c.charCodeAt(0);
    for (let i = 1; i <= m; i++) {
        const cur = new Array(n + 1).fill(0);
        for (let j = 1; j <= n; j++) {
            if (s1[i - 1] === s2[j - 1]) {
                cur[j] = prev[j - 1] + s1.charCodeAt(i - 1);
            } else {
                cur[j] = Math.max(prev[j], cur[j - 1]);
            }
        }
        prev = cur;
    }
    return total - 2 * prev[n];
}
