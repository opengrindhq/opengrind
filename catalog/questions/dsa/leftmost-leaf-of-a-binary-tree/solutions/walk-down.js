function leftmostLeaf(root) {
    let node = root;
    while (true) {
        if (node.left) node = node.left;
        else if (node.right) node = node.right;
        else return node.val;
    }
}
