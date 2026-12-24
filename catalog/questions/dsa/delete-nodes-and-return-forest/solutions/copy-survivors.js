function delNodes(root, toDelete) {
    const deleted = new Set(toDelete);
    // Record each node's parent first, without changing the tree.
    const parent = new Map();
    const nodes = [];
    const stack = root ? [[root, null]] : [];
    while (stack.length > 0) {
        const [node, above] = stack.pop();
        nodes.push(node);
        parent.set(node, above);
        for (const child of [node.left, node.right]) {
            if (child) stack.push([child, node]);
        }
    }
    // A fresh copy of the surviving part under node; a deleted node ends the copy.
    const copy = (node) => {
        if (!node || deleted.has(node.val)) return null;
        return new TreeNode(node.val, copy(node.left), copy(node.right));
    };
    const forest = [];
    for (const node of nodes) {
        const gone = deleted.has(node.val);
        const above = parent.get(node);
        // A survivor with no surviving parent is the top of a tree of its own.
        const top = !gone && (above === null || deleted.has(above.val));
        if (top) forest.push(copy(node));
    }
    return forest;
}
