function subtreeWithAllDeepest(root) {
    return walk(root)[1];
}

// Returns [height, top]: the nodes on the longest way down from node, and the root of the
// smallest subtree that holds all the deepest nodes at or below node.
function walk(node) {
    if (!node) return [0, null];
    const [leftHeight, leftTop] = walk(node.left);
    const [rightHeight, rightTop] = walk(node.right);
    let top;
    if (leftHeight > rightHeight) {
        top = leftTop;
    } else if (rightHeight > leftHeight) {
        top = rightTop;
    } else {
        // Both sides reach the same depth, so only this node holds all the deepest nodes.
        top = node;
    }
    const height = 1 + Math.max(leftHeight, rightHeight);
    return [height, top];
}
