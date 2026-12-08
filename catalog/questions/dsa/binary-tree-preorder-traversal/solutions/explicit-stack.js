function preorderTraversal(root) {
    const result = [];
    const stack = root === null ? [] : [root];
    while (stack.length > 0) {
        const node = stack.pop();
        result.push(node.val);
        if (node.right !== null) stack.push(node.right);
        if (node.left !== null) stack.push(node.left);
    }
    return result;
}
