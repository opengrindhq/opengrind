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
    let ancestor = p;
    while (ancestor) {
        marked.add(ancestor);
        ancestor = parent.get(ancestor);
    }
    let candidate = q;
    while (!marked.has(candidate)) {
        candidate = parent.get(candidate);
    }
    return candidate;
}
