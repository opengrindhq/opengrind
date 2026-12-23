function flatten(head) {
    // Visit every node in the new order: a node, then its child list in full, then the node after it.
    const order = [], stack = [head];
    let placed = 0;
    while (stack.length) {
        const node = stack.pop();
        if (!node) continue;
        order.push(node);
        stack.push(node.next);
        stack.push(node.child);  // on top, so it is taken first
        placed++;
    }
    for (let i = 0; i < placed; i++) {
        const node = order[i];
        node.child = null;
        node.prev = i > 0 ? order[i - 1] : null;
        node.next = i + 1 < placed ? order[i + 1] : null;
    }
    return placed ? order[0] : null;
}
