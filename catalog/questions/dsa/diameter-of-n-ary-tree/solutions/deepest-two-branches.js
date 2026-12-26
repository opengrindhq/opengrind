function diameter(root) {
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        for (const child of node.children) stack.push(child);
    }
    const height = new Map();
    let best = 0;
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        let first = 0, second = 0;
        for (const child of node.children) {
            const branch = height.get(child) + 1;
            if (branch > first) {
                second = first;
                first = branch;
            } else if (branch > second) {
                second = branch;
            }
        }
        height.set(node, first);
        // bend: the longest path whose highest node is this one.
        const bend = first + second;
        best = Math.max(best, bend);
    }
    return best;
}
