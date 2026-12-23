function diameterOfBinaryTree(root) {
    // The most nodes on a way down from node, which is also the edges from its parent down to there.
    function height(node) {
        if (!node) {
            return 0;
        }
        return 1 + Math.max(height(node.left), height(node.right));
    }

    function best(node) {
        if (!node) {
            return 0;
        }
        const left = height(node.left);
        const right = height(node.right);
        // bend: the longest path whose highest node is this one.
        const bend = left + right;
        return Math.max(bend, best(node.left), best(node.right));
    }

    return best(root);
}
