/**
 * @param {string} s
 * @return {string}
 */
function removeOuterParentheses(s) {
    const out = [];
    let depth = 0;
    for (const c of s) {
        if (c === "(") {
            if (depth > 0) out.push(c);
            depth++;
        } else {
            depth--;
            if (depth > 0) out.push(c);
        }
    }
    return out.join("");
}
