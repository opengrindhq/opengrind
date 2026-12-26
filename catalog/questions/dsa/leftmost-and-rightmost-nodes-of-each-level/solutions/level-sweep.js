function cornerValues(root) {
    const result = [];
    let level = root ? [root] : [];
    while (level.length > 0) {
        // level reads left to right, so its first and last nodes are the two ends. A lone node is written once.
        result.push(level[0].val);
        if (level.length > 1) result.push(level[level.length - 1].val);
        const nextLevel = [];
        for (const node of level) {
            if (node.left) nextLevel.push(node.left);
            if (node.right) nextLevel.push(node.right);
        }
        level = nextLevel;
    }
    return result;
}
