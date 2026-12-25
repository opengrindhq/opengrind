function findCousins(root, target) {
    // Each entry is a node with its parent. The root has no parent.
    let level = [[root, null]];
    while (level.length > 0) {
        const found = level.find(([node]) => node.val === target);
        if (found) {
            const targetParent = found[1];
            const cousins = [];
            // The target and its sibling share targetParent. Every other node here is a cousin.
            for (const [other, otherParent] of level) {
                if (otherParent !== targetParent) cousins.push(other.val);
            }
            return cousins.sort((a, b) => a - b);
        }
        const nextLevel = [];
        for (const [node] of level) {
            if (node.left) nextLevel.push([node.left, node]);
            if (node.right) nextLevel.push([node.right, node]);
        }
        level = nextLevel;
    }
    return [];
}
