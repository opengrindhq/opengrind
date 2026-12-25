function ceilInBst(root, key) {
    const values = [];
    const stack = [];
    let node = root;
    while (stack.length > 0 || node) {
        while (node) {
            stack.push(node);
            node = node.left;
        }
        node = stack.pop();
        values.push(node.val);
        node = node.right;
    }
    let best = -1;
    for (const v of values) {
        if (v >= key && (best === -1 || v < best)) {
            best = v;
        }
    }
    return best;
}
