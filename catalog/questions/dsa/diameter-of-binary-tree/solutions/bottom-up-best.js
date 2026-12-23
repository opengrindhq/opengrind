function diameterOfBinaryTree(root) {
    let best = 0;

    function depth(node) {
        if (!node) {
            return 0;
        }
        const left = depth(node.left);
        const right = depth(node.right);
        // bend: the longest path whose highest node is this one.
        const bend = left + right;
        best = Math.max(best, bend);
        // up: what this node hands its parent, its taller side plus the edge to the parent.
        const up = 1 + Math.max(left, right);
        return up;
    }

    depth(root);
    return best;
}
