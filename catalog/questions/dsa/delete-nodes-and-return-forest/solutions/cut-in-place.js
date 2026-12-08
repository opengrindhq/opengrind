function delNodes(root, toDelete) {
    const del = new Set(toDelete);
    const forest = [];
    const cut = (node) => {
        if (!node) return null;
        node.left = cut(node.left);
        node.right = cut(node.right);
        if (!del.has(node.val)) return node;
        if (node.left) forest.push(node.left);
        if (node.right) forest.push(node.right);
        return null;
    };
    const top = cut(root);
    if (top) forest.push(top);
    return forest;
}
