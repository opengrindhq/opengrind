function searchBST(root, val) {
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node === null) continue;
        const value = node.val;
        if (value === val) return node;
        stack.push(node.left);
        stack.push(node.right);
    }
    return null;
}
