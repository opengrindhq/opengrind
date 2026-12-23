/**
 * @param {string} s
 * @return {string}
 */
function removeOuterParentheses(s) {
    const out = [];
    for (let i = 0; i < s.length; i++) {
        const c = s[i];
        let before = 0;
        for (let j = 0; j < i; j++) before += s[j] === "(" ? 1 : -1;
        const after = before + (c === "(" ? 1 : -1);
        if ((c === "(" && before > 0) || (c === ")" && after > 0)) out.push(c);
    }
    return out.join("");
}
