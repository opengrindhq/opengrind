function maxPathSumBetweenLeaves(root) {
    let best = -1;

    // up: the largest sum on a path down from this node to a leaf, this node included.
    function bestBelow(node) {
        if (!node.left && !node.right) {
            const up = node.val;
            return up;
        }
        if (!node.left) {
            const right = bestBelow(node.right);
            const up = node.val + right;
            return up;
        }
        if (!node.right) {
            const left = bestBelow(node.left);
            const up = node.val + left;
            return up;
        }
        const left = bestBelow(node.left);
        const right = bestBelow(node.right);
        // total: the largest path whose highest node is this one.
        const total = left + node.val + right;
        best = Math.max(best, total);
        // A path that goes on to the parent can use only one side.
        const up = node.val + Math.max(left, right);
        return up;
    }

    bestBelow(root);
    return best;
}
