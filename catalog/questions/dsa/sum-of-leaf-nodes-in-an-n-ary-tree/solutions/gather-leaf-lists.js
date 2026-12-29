function gather(node) {
    if (node.children.length === 0) return [node.val];
    const parts = [];
    for (const child of node.children) parts.push(gather(child));
    // Every value below this node is copied into a new list.
    const leaves = [];
    for (const part of parts) {
        for (const value of part) leaves.push(value);
    }
    return leaves;
}

function sumLeafNodes(root) {
    if (!root) return 0;
    let total = 0;
    for (const value of gather(root)) total += value;
    return total;
}
