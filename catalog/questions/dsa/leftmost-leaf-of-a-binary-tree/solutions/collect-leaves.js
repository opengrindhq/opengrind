function leftmostLeaf(root) {
    const leaves = [];

    function visit(node) {
        if (!node.left && !node.right) leaves.push(node.val);
        if (node.left) visit(node.left);
        if (node.right) visit(node.right);
    }

    visit(root);
    return leaves[0];
}
