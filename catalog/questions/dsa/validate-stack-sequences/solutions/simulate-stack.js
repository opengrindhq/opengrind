function validateStackSequences(pushed, popped) {
    const stack = [];
    let next = 0;
    for (const value of pushed) {
        stack.push(value);
        // Remove as soon as the top is the value the popped list wants next.
        while (stack.length > 0 && stack[stack.length - 1] === popped[next]) {
            stack.pop();
            next++;
        }
    }
    return next === popped.length;
}
