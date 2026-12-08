function reverseFirstK(queue, k) {
    const stack = [];
    for (let i = 0; i < k; i++) {
        stack.push(queue[i]);
    }
    const out = [];
    while (stack.length > 0) {
        out.push(stack.pop());
    }
    for (let i = k; i < queue.length; i++) {
        out.push(queue[i]);
    }
    return out;
}
