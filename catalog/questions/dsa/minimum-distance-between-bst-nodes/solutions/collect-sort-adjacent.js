function minDiffInBST(root) {
    const values = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        values.push(node.val);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    values.sort((a, b) => a - b);
    let best = Infinity;
    for (let i = 1; i < values.length; i++) {
        const smaller = values[i - 1];
        const larger = values[i];
        const gap = larger - smaller;
        best = Math.min(best, gap);
    }
    return best;
}
