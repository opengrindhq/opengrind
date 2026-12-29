function minLeafCut(root) {
    if (!root) return 0;
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const cost = new Map();
    for (let i = order.length - 1; i >= 0; i--) {
        const parent = order[i];
        cost.set(parent, 0);
        for (const child of [parent.left, parent.right]) {
            if (!child) continue;
            const soFar = cost.get(parent);
            const leaf = !child.left && !child.right;
            const below = leaf ? Infinity : cost.get(child);
            const price = Math.min(child.val, below);
            const total = soFar + price;
            cost.set(parent, total);
        }
    }
    return cost.get(root);
}
