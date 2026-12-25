/**
 * @param {string} s
 * @return {string}
 */
function reverseParentheses(s) {
    const n = s.length;
    const partner = new Array(n).fill(0);
    const opened = [];
    for (let i = 0; i < n; i++) {
        if (s[i] === "(") {
            opened.push(i);
        } else if (s[i] === ")") {
            const j = opened.pop();
            partner[i] = j;
            partner[j] = i;
        }
    }
    const out = [];
    let i = 0, step = 1;
    while (i < n) {
        if (s[i] === "(" || s[i] === ")") {
            const mate = partner[i];
            i = mate;
            step = -step;
        } else {
            out.push(s[i]);
        }
        i += step;
    }
    return out.join("");
}
