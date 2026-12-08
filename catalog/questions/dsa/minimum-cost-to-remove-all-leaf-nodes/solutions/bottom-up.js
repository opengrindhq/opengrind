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
        const node = order[i];
        let total = 0;
        for (const child of [node.left, node.right]) {
            if (!child) continue;
            if (!child.left && !child.right) total += child.val;
            else total += Math.min(child.val, cost.get(child));
        }
        cost.set(node, total);
    }
    return cost.get(root);
}
