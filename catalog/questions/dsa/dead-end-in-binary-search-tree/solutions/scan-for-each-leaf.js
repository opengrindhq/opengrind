function isDeadEnd(root) {
    const leaves = [];
    const stack = root != null ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.left == null && node.right == null) leaves.push(node.val);
        if (node.left != null) stack.push(node.left);
        if (node.right != null) stack.push(node.right);
    }
    for (const v of leaves) {
        const below = v - 1;
        const above = v + 1;
        // Positive values start at 1, so a leaf of 1 has nothing on its left.
        let leftFull = v === 1;
        let rightFull = false;
        // Walk the whole tree again, looking for the two neighbouring values.
        stack.push(root);
        while (stack.length > 0) {
            const node = stack.pop();
            if (node.val === below) leftFull = true;
            if (node.val === above) rightFull = true;
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        if (leftFull && rightFull) return true;
    }
    return false;
}
