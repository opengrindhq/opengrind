function minDepth(root) {
    if (root === null) return 0;
    let level = [root];
    let depth = 0;
    while (level.length > 0) {
        depth++;
        const nextLevel = [];
        for (const node of level) {
            if (node.left === null && node.right === null) return depth;
            if (node.left !== null) nextLevel.push(node.left);
            if (node.right !== null) nextLevel.push(node.right);
        }
        level = nextLevel;
    }
    return depth;
}
