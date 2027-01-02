function countEqualSubtreeSums(root) {
    if (!root) return 0;
    // Parents come before their children in `order`, so walk it backwards.
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const sums = new Map();
    let count = 0;
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        const left = node.left ? sums.get(node.left) : 0;
        const right = node.right ? sums.get(node.right) : 0;
        const total = left + right + node.val;
        sums.set(node, total);
        const passes = left === node.val && right === node.val;
        if (passes) count++;
    }
    return count;
}
