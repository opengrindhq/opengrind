function addOneRow(root, val, depth) {
    if (depth === 1) return new TreeNode(val, root, null);
    // The nodes on the level just above the new row.
    let level = [root];
    for (let d = 2; d < depth; d++) {
        const next = [];
        for (const node of level) {
            if (node.left !== null) next.push(node.left);
            if (node.right !== null) next.push(node.right);
        }
        level = next;
    }
    for (const node of level) {
        node.left = new TreeNode(val, node.left, null);
        node.right = new TreeNode(val, null, node.right);
    }
    return root;
}
