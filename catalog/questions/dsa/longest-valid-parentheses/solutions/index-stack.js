function longestValidParentheses(s) {
    let best = 0;
    const stack = [-1];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "(") {
            stack.push(i);
        } else {
            stack.pop();
            if (stack.length === 0) stack.push(i);
            else best = Math.max(best, i - stack[stack.length - 1]);
        }
    }
    return best;
}
