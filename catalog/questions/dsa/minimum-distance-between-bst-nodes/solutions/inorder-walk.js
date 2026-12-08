function minDiffInBST(root) {
    const pending = [];
    let best = Infinity;
    let prev = null;
    let node = root;
    // Left, then node, then right: the values come out from smallest to largest.
    while (node || pending.length > 0) {
        while (node) {
            pending.push(node);
            node = node.left;
        }
        node = pending.pop();
        if (prev !== null) best = Math.min(best, node.val - prev);
        prev = node.val;
        node = node.right;
    }
    return best;
}
