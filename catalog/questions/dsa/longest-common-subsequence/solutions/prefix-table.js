/**
 * @param {string} text1
 * @param {string} text2
 * @return {number}
 */
function longestCommonSubsequence(text1, text2) {
    const m = text1.length, n = text2.length;
    // above[j]: the answer for the first i - 1 letters of text1 and the first j of text2.
    // An empty beginning shares nothing, so the row before the first letter is all 0.
    let above = new Array(n + 1).fill(0);
    for (let i = 1; i <= m; i++) {
        const a = text1[i - 1];
        const row = new Array(n + 1).fill(0);
        for (let j = 1; j <= n; j++) {
            const b = text2[j - 1];
            const diag = above[j - 1], up = above[j], left = row[j - 1];
            if (a === b) {
                // Both beginnings end in the same letter: end the shared letters with it.
                row[j] = diag + 1;
            } else if (up >= left) {
                // The letters differ, so one is not used: drop a (up) or drop b (left).
                row[j] = up;
            } else {
                row[j] = left;
            }
        }
        above = row;
    }
    return above[n];
}
