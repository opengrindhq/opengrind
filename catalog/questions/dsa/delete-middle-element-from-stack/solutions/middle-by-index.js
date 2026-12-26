function deleteMiddleElement(stack) {
    const mid = Math.floor((stack.length - 1) / 2);
    const result = [];
    for (let i = 0; i < stack.length; i++) {
        if (i !== mid) {
            result.push(stack[i]);
        }
    }
    return result;
}
