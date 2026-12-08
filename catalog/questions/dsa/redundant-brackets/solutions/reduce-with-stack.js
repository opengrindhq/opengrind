/**
 * @param {string} s
 * @return {boolean}
 */
function redundantBrackets(s) {
    const stack = [];
    for (const c of s) {
        if (c !== ')') {
            stack.push(c);
            continue;
        }
        let hasOp = false;
        while (stack[stack.length - 1] !== '(') {
            const top = stack.pop();
            if ('+-*/'.includes(top)) hasOp = true;
        }
        stack.pop();
        if (!hasOp) return true;
        stack.push('x');
    }
    return false;
}
