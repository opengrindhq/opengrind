function pathSum(root, targetSum) {
    if (!root) return [];
    const leaves = [];
    const pending = [root];
    while (pending.length > 0) {
        const node = pending.pop();
        if (!node.left && !node.right) leaves.push(node);
        for (const child of [node.left, node.right]) {
            if (child) pending.push(child);
        }
    }
    const answers = [];
    for (const leaf of leaves) {
        const path = findPath(root, leaf);
        const total = path.reduce((sum, value) => sum + value, 0);
        if (total === targetSum) answers.push(path);
    }
    return answers;
}

// Search from the root until the target node is reached, and return the values on the way.
function findPath(root, target) {
    const pending = [[root, [root.val]]];
    while (pending.length > 0) {
        const [node, path] = pending.pop();
        if (node === target) return path;
        if (node.right) pending.push([node.right, [...path, node.right.val]]);
        if (node.left) pending.push([node.left, [...path, node.left.val]]);
    }
    return [];
}
