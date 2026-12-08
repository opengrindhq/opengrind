function balanceBst(root) {
    const values = [];
    const pending = [];
    let node = root;
    while (pending.length > 0 || node != null) {
        while (node != null) {
            pending.push(node);
            node = node.left;
        }
        node = pending.pop();
        values.push(node.val);
        node = node.right;
    }
    return buildRange(values, 0, values.length);
}

function buildRange(values, lo, hi) {
    if (lo >= hi) return null;
    const mid = Math.floor((lo + hi) / 2);
    return new TreeNode(values[mid], buildRange(values, lo, mid), buildRange(values, mid + 1, hi));
}
