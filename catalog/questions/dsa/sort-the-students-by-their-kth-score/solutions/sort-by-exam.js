/**
 * @param {number[][]} score
 * @param {number} k
 * @return {number[][]}
 */
function sortTheStudents(score, k) {
    const keys = score.map((row, i) => [row[k], i]); // exam k's score, then whose row it is
    keys.sort((a, b) => b[0] - a[0]);
    const result = [];
    for (const [mark, i] of keys) {
        result.push(score[i]); // the whole row moves
    }
    return result;
}
