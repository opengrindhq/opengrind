function minDepth(root) {
    if (root === null) return 0;
    let level = [root];
    let depth = 0;
    while (level.length > 0) {
        depth++;
        const next = [];
        for (const node of level) {
            if (node.left === null && node.right === null) return depth;
            if (node.left !== null) next.push(node.left);
            if (node.right !== null) next.push(node.right);
        }
        level = next;
    }
    return depth;
}
