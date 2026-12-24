function maxAncestorDiff(root) {
    // For every node, compare it with every node below it.
    let best = 0;
    const stack = [root];
    while (stack.length > 0) {
        const top = stack.pop();
        const below = [top.left, top.right];
        while (below.length > 0) {
            const node = below.pop();
            if (node !== null) {
                const gap = Math.abs(top.val - node.val);
                best = Math.max(best, gap);
                below.push(node.left);
                below.push(node.right);
            }
        }
        if (top.left !== null) stack.push(top.left);
        if (top.right !== null) stack.push(top.right);
    }
    return best;
}
