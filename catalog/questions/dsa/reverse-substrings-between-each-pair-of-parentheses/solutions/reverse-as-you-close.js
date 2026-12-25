/**
 * @param {string} s
 * @return {string}
 */
function reverseParentheses(s) {
    const stack = [[]];
    for (const ch of s) {
        if (ch === "(") {
            stack.push([]);
        } else if (ch === ")") {
            const done = stack.pop();
            done.reverse();
            for (const letter of done) {
                stack[stack.length - 1].push(letter);
            }
        } else {
            stack[stack.length - 1].push(ch);
        }
    }
    return stack[0].join("");
}
