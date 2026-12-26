function sortStack(stack) {
    if (stack.length === 0) return;
    const top = stack.pop();
    sortStack(stack);
    insertSorted(stack, top);
}

function insertSorted(stack, value) {
    const fits = stack.length === 0 || stack[stack.length - 1] >= value;
    if (fits) {
        stack.push(value);
        return;
    }
    const lifted = stack.pop();
    insertSorted(stack, value);
    stack.push(lifted);
}
