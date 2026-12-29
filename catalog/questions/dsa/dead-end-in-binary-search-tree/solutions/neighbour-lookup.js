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
        const below = v - 1;
        const above = v + 1;
        // A leaf of 1 has nothing on its left, since 0 is not a valid value.
        const leftFull = v === 1 || values.has(below);
        if (leftFull && values.has(above)) return true;
    }
    return false;
}
