/**
 * @param {string} s
 * @return {number}
 */
function sumScores(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let score = 0;
        while (start + score < n && s[score] === s[start + score]) {
            score++;
        }
        total += score;
    }
    return total;
}
