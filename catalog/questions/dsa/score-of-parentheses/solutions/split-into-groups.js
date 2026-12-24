/**
 * @param {string} s
 * @return {number}
 */
function scoreOfParentheses(s) {
    let total = 0, depth = 0, start = 0;
    for (let i = 0; i < s.length; i++) {
        depth += s[i] === "(" ? 1 : -1;
        if (depth === 0) {  // the group that began at start ends here
            const inner = s.slice(start + 1, i);
            const worth = inner === "" ? 1 : 2 * scoreOfParentheses(inner);
            total += worth;
            start = i + 1;
        }
    }
    return total;
}
