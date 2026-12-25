function balanceBst(root) {
    // Read the values in order with an explicit stack, so a 10,000-node chain never overflows the call stack.
    const values = [];
    const pending = [];
    let node = root;
    while (pending.length > 0 || node != null) {
        while (node != null) {
            pending.push(node);
            node = node.left;
        }
        const top = pending.pop();
        values.push(top.val);
        node = top.right;
    }
    return buildRange(values, 0, values.length);
}

function buildRange(values, lo, hi) {
    // Builds the tree for the positions from lo up to, but not including, hi.
    if (lo >= hi) return null;
    const mid = Math.floor((lo + hi) / 2);
    const made = new TreeNode(values[mid]);
    made.left = buildRange(values, lo, mid);
    made.right = buildRange(values, mid + 1, hi);
    return made;
}
