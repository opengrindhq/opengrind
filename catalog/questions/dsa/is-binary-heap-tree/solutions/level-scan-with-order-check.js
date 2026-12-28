function isHeap(root) {
    if (root == null) return true;
    // Missing children wait here too, so the walk reads every gap in its place.
    const pending = [root];
    let head = 0;
    let gap = false, isMax = true, isMin = true;
    while (head < pending.length) {
        const node = pending[head++];
        if (node == null) { gap = true; continue; }
        if (gap) return false;
        for (const child of [node.left, node.right]) {
            if (child != null) {
                if (node.val <= child.val) isMax = false;
                if (node.val >= child.val) isMin = false;
            }
            pending.push(child);
        }
    }
    return isMax || isMin;
}
