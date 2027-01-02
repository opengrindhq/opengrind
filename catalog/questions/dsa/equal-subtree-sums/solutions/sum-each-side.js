function countEqualSubtreeSums(root) {
    if (!root) return 0;
    let count = 0;
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        const left = sideSum(node.left);
        const right = sideSum(node.right);
        const passes = left === node.val && right === node.val;
        if (passes) count++;
        if (node.right) stack.push(node.right);
        if (node.left) stack.push(node.left);
    }
    return count;
}

// Add up every value in one subtree, from scratch. An empty one sums to 0.
function sideSum(top) {
    let total = 0;
    const stack = top ? [top] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        total += node.val;
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    return total;
}
