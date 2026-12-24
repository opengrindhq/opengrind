function levelOrder(root) {
    if (root === null) return [];
    const levels = [];
    // Taking from the front of an array is slow, so each depth gets its own array instead of a count.
    let pending = [root];
    while (pending.length > 0) {
        const level = [];
        const next = [];
        for (const node of pending) {
            level.push(node.val);
            for (const child of node.children) next.push(child);
        }
        levels.push(level);
        pending = next;
    }
    return levels;
}
