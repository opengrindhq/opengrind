function preorder(root) {
    const out = [];
    function walk(node) {
        if (!node) return;
        const value = node.val;
        out.push(value);
        for (const child of node.children) walk(child);
    }
    walk(root);
    return out;
}
