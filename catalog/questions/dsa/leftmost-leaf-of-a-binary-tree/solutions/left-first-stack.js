function leftmostLeaf(root) {
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (!node.left && !node.right) return node.val;
        if (node.right) stack.push(node.right);
        if (node.left) stack.push(node.left);
    }
}
