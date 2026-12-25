function bstToGst(root) {
    let total = 0;
    function visit(node) {
        if (node === null) return;
        visit(node.right);
        const original = node.val;
        total += original;
        node.val = total;
        visit(node.left);
    }
    visit(root);
    return root;
}
