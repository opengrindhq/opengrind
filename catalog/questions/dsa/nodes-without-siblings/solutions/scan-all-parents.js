function nodesWithoutSiblings(root) {
    if (!root) return [];
    const nodes = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        nodes.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const result = [];
    let looks = 0; // how many nodes all the searches looked at
    for (const node of nodes) {
        if (node === root) continue;
        for (const parent of nodes) {
            looks++;
            if (parent.left === node || parent.right === node) {
                if (!parent.left || !parent.right) result.push(node.val);
                break;
            }
        }
    }
    return result;
}
