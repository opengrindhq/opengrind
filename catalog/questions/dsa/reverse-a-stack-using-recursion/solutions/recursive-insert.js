function reverseStack(stack) {
    if (stack.length <= 1) return;
    const top = stack.pop();
    reverseStack(stack);
    insertAtBottom(stack, top);
}

function insertAtBottom(stack, value) {
    if (stack.length === 0) {
        stack.push(value);
        return;
    }
    const above = stack.pop();
    insertAtBottom(stack, value);
    stack.push(above);
}
