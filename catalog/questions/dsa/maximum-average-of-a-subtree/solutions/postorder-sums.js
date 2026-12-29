function maxAverage(root) {
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const sums = new Map();
    const sizes = new Map();
    let best = -Infinity;
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        let total = node.val;
        let count = 1;
        if (node.left) {
            total += sums.get(node.left);
            count += sizes.get(node.left);
        }
        if (node.right) {
            total += sums.get(node.right);
            count += sizes.get(node.right);
        }
        sums.set(node, total);
        sizes.set(node, count);
        const average = total / count;
        best = Math.max(best, average);
    }
    return best;
}
