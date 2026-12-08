function cornerValues(root) {
    const result = [];
    let level = root ? [root] : [];
    while (level.length > 0) {
        result.push(level[0].val);
        if (level.length > 1) result.push(level[level.length - 1].val);
        const next = [];
        for (const node of level) {
            if (node.left) next.push(node.left);
            if (node.right) next.push(node.right);
        }
        level = next;
    }
    return result;
}
