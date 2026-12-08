function levelOrder(root) {
    if (root === null) return [];
    const levels = [];
    let current = [root];
    while (current.length > 0) {
        levels.push(current.map((node) => node.val));
        const next = [];
        for (const node of current) {
            for (const child of node.children) next.push(child);
        }
        current = next;
    }
    return levels;
}
