/**
 * @param {string} s
 * @return {number}
 */
function scoreOfParentheses(s) {
    let score = 0, depth = 0;
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "(") {
            depth++;
        } else {
            depth--;
            if (s[i - 1] === "(") {
                const worth = 2 ** depth;  // doubled once for each pair still open around it
                score += worth;
            }
        }
    }
    return score;
}
