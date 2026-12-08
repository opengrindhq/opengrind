function sortStack(stack) {
    if (stack.length === 0) return;
    const top = stack.pop();
    sortStack(stack);
    insertSorted(stack, top);
}

function insertSorted(stack, value) {
    if (stack.length === 0 || stack[stack.length - 1] >= value) {
        stack.push(value);
        return;
    }
    const top = stack.pop();
    insertSorted(stack, value);
    stack.push(top);
}
