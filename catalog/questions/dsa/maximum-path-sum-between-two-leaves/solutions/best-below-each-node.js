function maxPathSumBetweenLeaves(root) {
    let best = -1;

    function bestBelow(node) {
        if (!node.left && !node.right) {
            return node.val;
        }
        if (!node.left) {
            return node.val + bestBelow(node.right);
        }
        if (!node.right) {
            return node.val + bestBelow(node.left);
        }
        const left = bestBelow(node.left);
        const right = bestBelow(node.right);
        best = Math.max(best, left + node.val + right);
        return node.val + Math.max(left, right);
    }

    bestBelow(root);
    return best;
}
