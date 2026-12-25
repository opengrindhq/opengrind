function bstToGst(root) {
    const values = [];
    let stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        values.push(node.val);
        if (node.left !== null) stack.push(node.left);
        if (node.right !== null) stack.push(node.right);
    }
    stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        const original = node.val;
        const larger = values.filter((v) => v > original);
        const added = larger.reduce((sum, v) => sum + v, 0);
        node.val = original + added;
        if (node.left !== null) stack.push(node.left);
        if (node.right !== null) stack.push(node.right);
    }
    return root;
}
