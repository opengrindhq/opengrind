function rangeSumBST(root, low, high) {
    const values = [];
    const stack = root ? [root] : [];
    while (stack.length > 0) {
        const node = stack.pop();
        values.push(node.val);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    let total = 0;
    for (const v of values) {
        if (low <= v && v <= high) total += v;
    }
    return total;
}
