/**
 * @param {string} s1
 * @param {string} s2
 * @return {number}
 */
function minimumDeleteSum(s1, s2) {
    const m = s1.length;
    const n = s2.length;
    let total = 0;
    for (const c of s1 + s2) total += c.charCodeAt(0);
    // above[j]: the most value the first i - 1 letters of s1 and the first j letters of s2 can both keep.
    let above = new Array(n + 1).fill(0);
    for (let i = 1; i <= m; i++) {
        const a = s1[i - 1];
        const value = s1.charCodeAt(i - 1);
        const row = new Array(n + 1).fill(0);
        for (let j = 1; j <= n; j++) {
            const b = s2[j - 1];
            const diag = above[j - 1], up = above[j], left = row[j - 1];
            if (a === b) {
                // Keep the pair: it adds its value to the best without both letters.
                row[j] = diag + value;
            } else {
                // They can't be kept as a pair: leave out a (up) or leave out b (left).
                row[j] = Math.max(up, left);
            }
        }
        above = row;
    }
    // A kept letter is saved in both strings, so its value comes off the total twice.
    return total - 2 * above[n];
}
