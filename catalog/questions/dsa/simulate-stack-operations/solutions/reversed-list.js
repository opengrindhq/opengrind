function simulateStackOperations(elements, operations) {
    const stack = elements.slice().reverse();
    const popped = [];
    for (const op of operations) {
        if (op === 'pop') {
            popped.push(stack.pop());
        } else if (op.startsWith('push ')) {
            stack.push(Number(op.slice(5)));
        }
    }
    return popped;
}
