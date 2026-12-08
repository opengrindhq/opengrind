function nodesWithoutSiblings(root) {
    const result = [];
    const stack = root ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.left && !node.right) result.push(node.left.val);
        if (node.right && !node.left) result.push(node.right.val);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    return result;
}
