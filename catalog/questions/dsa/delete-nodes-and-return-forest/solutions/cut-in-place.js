function delNodes(root, toDelete) {
    const deleted = new Set(toDelete);
    const forest = [];
    // Returns the node if it survives, otherwise null. Surviving children of a deleted node join the forest.
    const cut = (node) => {
        if (!node) return null;
        node.left = cut(node.left);
        node.right = cut(node.right);
        const gone = deleted.has(node.val);
        if (gone) {
            if (node.left) forest.push(node.left);
            if (node.right) forest.push(node.right);
        }
        const kept = gone ? null : node;
        return kept;
    };
    const top = cut(root);
    if (top) forest.push(top);
    return forest;
}
