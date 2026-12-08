function subtreeWithAllDeepest(root) {
    return walk(root)[1];
}

// Returns [height of this subtree, root of the smallest subtree holding all its deepest nodes].
function walk(node) {
    if (!node) return [0, null];
    const left = walk(node.left);
    const right = walk(node.right);
    if (left[0] > right[0]) return [left[0] + 1, left[1]];
    if (right[0] > left[0]) return [right[0] + 1, right[1]];
    // Both sides reach the same depth, so only this node holds all the deepest nodes.
    return [left[0] + 1, node];
}
