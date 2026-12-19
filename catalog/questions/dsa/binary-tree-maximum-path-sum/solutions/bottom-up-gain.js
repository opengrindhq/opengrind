function maxPathSum(root) {
    const order = [];
    const stack = [root];
    while (stack.length) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    // gain.get(node): the best path that starts at node and goes down one side, or stops at node.
    const gain = new Map();
    let best = root.val;
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        const left = node.left ? Math.max(gain.get(node.left), 0) : 0;
        const right = node.right ? Math.max(gain.get(node.right), 0) : 0;
        // bend: the best path whose highest node is this one, down both sides.
        const bend = node.val + left + right;
        best = Math.max(best, bend);
        // up: what this node hands its parent, one side only.
        const up = node.val + Math.max(left, right);
        gain.set(node, up);
    }
    return best;
}
