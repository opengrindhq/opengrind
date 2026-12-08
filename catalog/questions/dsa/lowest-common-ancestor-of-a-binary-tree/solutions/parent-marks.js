function lowestCommonAncestor(root, p, q) {
    const parent = new Map();
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.left) {
            parent.set(node.left, node);
            stack.push(node.left);
        }
        if (node.right) {
            parent.set(node.right, node);
            stack.push(node.right);
        }
    }
    const marked = new Set();
    for (let node = p; node; node = parent.get(node)) {
        marked.add(node);
    }
    let node = q;
    while (!marked.has(node)) {
        node = parent.get(node);
    }
    return node;
}
