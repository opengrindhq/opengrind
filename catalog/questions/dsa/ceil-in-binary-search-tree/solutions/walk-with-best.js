function ceilInBst(root, key) {
    let best = -1;
    let node = root;
    while (node) {
        if (node.val >= key) {
            best = node.val;
            node = node.left;
        } else {
            node = node.right;
        }
    }
    return best;
}
