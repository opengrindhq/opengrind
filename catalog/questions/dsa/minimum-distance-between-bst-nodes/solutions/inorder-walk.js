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
        const current = pending.pop();
        const value = current.val;
        if (prev !== null) {
            const gap = value - prev;
            best = Math.min(best, gap);
        }
        prev = value;
        node = current.right;
    }
    return best;
}
