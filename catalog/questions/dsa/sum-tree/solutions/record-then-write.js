function sumTree(root) {
    const nodes = [];
    const todo = root ? [root] : [];
    while (todo.length > 0) {
        const node = todo.pop();
        nodes.push(node);
        if (node.left) todo.push(node.left);
        if (node.right) todo.push(node.right);
    }
    const totals = nodes.map((node) => (node.left ? node.left.val : 0) + (node.right ? node.right.val : 0));
    nodes.forEach((node, i) => { node.val = totals[i]; });
    const result = [];
    if (root) todo.push(root);
    while (todo.length > 0) {
        const node = todo.pop();
        result.push(node.val);
        if (node.right) todo.push(node.right);
        if (node.left) todo.push(node.left);
    }
    return result;
}
