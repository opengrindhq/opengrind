function isHeap(root) {
    if (root == null) return true;
    const queue = [root];
    let head = 0;
    let gap = false, isMax = true, isMin = true;
    while (head < queue.length) {
        const node = queue[head++];
        if (node == null) { gap = true; continue; }
        if (gap) return false;
        for (const child of [node.left, node.right]) {
            if (child != null) {
                if (node.val <= child.val) isMax = false;
                if (node.val >= child.val) isMin = false;
            }
            queue.push(child);
        }
    }
    return isMax || isMin;
}
