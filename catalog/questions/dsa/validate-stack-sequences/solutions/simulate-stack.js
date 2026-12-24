function validateStackSequences(pushed, popped) {
    const stack = [];
    let nextPop = 0;
    for (const value of pushed) {
        stack.push(value);
        // Remove as soon as the top is the value the popped list wants next.
        while (stack.length > 0 && stack[stack.length - 1] === popped[nextPop]) {
            stack.pop();
            nextPop++;
        }
    }
    return nextPop === popped.length;
}
