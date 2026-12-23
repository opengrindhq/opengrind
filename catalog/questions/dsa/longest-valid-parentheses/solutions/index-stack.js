function longestValidParentheses(s) {
    let best = 0;
    const stack = [-1]; // positions with no partner yet; -1 is the place just before the string
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "(") {
            stack.push(i);
        } else {
            stack.pop();
            if (stack.length === 0) {
                // This ")" has no partner, so no later piece can start before it.
                stack.push(i);
            } else {
                const edge = stack[stack.length - 1]; // the last bracket with no partner
                const length = i - edge;
                best = Math.max(best, length);
            }
        }
    }
    return best;
}
