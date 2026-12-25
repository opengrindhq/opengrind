function subtreeWithAllDeepest(root) {
    let node = root;
    while (true) {
        const left = height(node.left);
        const right = height(node.right);
        // Both sides reach the deepest level, so only this node holds all the deepest nodes.
        if (left === right) return node;
        if (left > right) {
            node = node.left;
        } else {
            node = node.right;
        }
    }
}

// The number of nodes on the longest way down from node.
function height(node) {
    if (!node) return 0;
    return 1 + Math.max(height(node.left), height(node.right));
}
