/**
 * @param {string} text1
 * @param {string} text2
 * @return {number}
 */
function longestCommonSubsequence(text1, text2) {
    const n = text2.length;
    let above = new Array(n + 1).fill(0);
    for (const a of text1) {
        const row = new Array(n + 1).fill(0);
        for (let j = 1; j <= n; j++) {
            if (a === text2[j - 1]) {
                row[j] = above[j - 1] + 1;
            } else if (above[j] >= row[j - 1]) {
                row[j] = above[j];
            } else {
                row[j] = row[j - 1];
            }
        }
        above = row;
    }
    return above[n];
}
