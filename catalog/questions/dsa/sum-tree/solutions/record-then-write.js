function sumTree(root) {
    const nodes = [];
    const todo = root ? [root] : [];
    while (todo.length > 0) {
        const node = todo.pop();
        nodes.push(node);
        if (node.left) todo.push(node.left);
        if (node.right) todo.push(node.right);
    }
    // Read only: every child still holds its original value.
    const totals = [];
    for (const node of nodes) {
        const left = node.left ? node.left.val : 0;
        const right = node.right ? node.right.val : 0;
        const total = left + right;
        totals.push(total);
    }
    // Every total is noted, so the original values can go.
    for (let i = 0; i < nodes.length; i++) {
        const newValue = totals[i];
        nodes[i].val = newValue;
    }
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
