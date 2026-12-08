function sumLeafNodes(root) {
    if (!root) return 0;
    let total = 0;
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.children.length === 0) {
            total += node.val;
        } else {
            for (const child of node.children) stack.push(child);
        }
    }
    return total;
}
