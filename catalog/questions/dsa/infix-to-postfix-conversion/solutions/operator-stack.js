/**
 * @param {string} expression
 * @return {string}
 */
function toPostfix(expression) {
    const rank = { "+": 1, "-": 1, "*": 2, "/": 2, "^": 3 };
    const out = [];
    const ops = [];
    for (const ch of expression) {
        if (ch === "(") {
            ops.push(ch);
        } else if (ch === ")") {
            while (ops[ops.length - 1] !== "(") out.push(ops.pop());
            ops.pop();
        } else if (ch in rank) {
            while (ops.length > 0 && ops[ops.length - 1] !== "(" &&
                   (rank[ops[ops.length - 1]] > rank[ch] ||
                    (rank[ops[ops.length - 1]] === rank[ch] && ch !== "^"))) {
                out.push(ops.pop());
            }
            ops.push(ch);
        } else {
            out.push(ch);
        }
    }
    while (ops.length > 0) out.push(ops.pop());
    return out.join("");
}
