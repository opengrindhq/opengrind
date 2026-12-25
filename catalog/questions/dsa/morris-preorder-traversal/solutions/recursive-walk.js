function preorderTraversal(root) {
    const out = [];

    function visit(node) {
        if (!node) return;
        const value = node.val;
        out.push(value);
        visit(node.left);
        visit(node.right);
    }

    visit(root);
    return out;
}
