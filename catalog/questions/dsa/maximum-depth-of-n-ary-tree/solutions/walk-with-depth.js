function maxDepth(root) {
    if (root === null) return 0;
    let best = 0;
    const stack = [[root, 1]];
    while (stack.length > 0) {
        const [node, depth] = stack.pop();
        best = Math.max(best, depth);
        for (const child of node.children) stack.push([child, depth + 1]);
    }
    return best;
}
