function findCousins(root, target) {
    let level = [[root, null]];
    while (level.length > 0) {
        const found = level.find(([node]) => node.val === target);
        if (found) {
            const targetParent = found[1];
            return level
                .filter(([, parent]) => parent !== targetParent)
                .map(([node]) => node.val)
                .sort((a, b) => a - b);
        }
        const next = [];
        for (const [node] of level) {
            if (node.left) next.push([node.left, node]);
            if (node.right) next.push([node.right, node]);
        }
        level = next;
    }
    return [];
}
