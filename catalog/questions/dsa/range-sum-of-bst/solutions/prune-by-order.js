function rangeSumBST(root, low, high) {
    let total = 0;
    const stack = root ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        if (low <= node.val && node.val <= high) total += node.val;
        if (node.val > low && node.left) stack.push(node.left);
        if (node.val < high && node.right) stack.push(node.right);
    }
    return total;
}
