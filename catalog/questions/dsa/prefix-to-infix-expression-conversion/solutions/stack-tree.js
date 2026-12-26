/**
 * @param {string} expression
 * @return {string}
 */
function prefixToInfix(expression) {
    // Read right to left: each operator takes the top two pieces. The first one popped is its left operand.
    const stack = [];
    for (let i = expression.length - 1; i >= 0; i--) {
        const ch = expression[i];
        if ('+-*/'.includes(ch)) {
            const left = stack.pop();
            const right = stack.pop();
            stack.push({ op: ch, left: left, right: right });
        } else {
            stack.push(ch);
        }
    }
    // Write the last piece out in order. The to-write list replaces recursion, so long chains never hit the call-stack limit.
    const out = [];
    const work = [stack[stack.length - 1]];
    while (work.length > 0) {
        const item = work.pop();
        if (typeof item === 'string') {
            out.push(item);
        } else {
            work.push(')');
            work.push(item.right);
            work.push(item.op);
            work.push(item.left);
            work.push('(');
        }
    }
    return out.join('');
}
