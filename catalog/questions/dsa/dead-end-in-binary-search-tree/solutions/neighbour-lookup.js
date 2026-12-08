function isDeadEnd(root) {
    const values = new Set();
    const leaves = [];
    const stack = root != null ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        values.add(node.val);
        if (node.left == null && node.right == null) leaves.push(node.val);
        if (node.left != null) stack.push(node.left);
        if (node.right != null) stack.push(node.right);
    }
    for (const v of leaves) {
        // A leaf of 1 has nothing on its left, since 0 is not a valid value.
        const leftFull = v === 1 || values.has(v - 1);
        if (leftFull && values.has(v + 1)) return true;
    }
    return false;
}
