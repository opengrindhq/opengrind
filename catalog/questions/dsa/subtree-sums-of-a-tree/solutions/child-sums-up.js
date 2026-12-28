function subtreeSums(root) {
    if (!root) return [];
    const nodes = [root];
    const parents = [-1];
    for (let i = 0; i < nodes.length; i++) {
        const node = nodes[i];
        if (node.left) {
            nodes.push(node.left);
            parents.push(i);
        }
        if (node.right) {
            nodes.push(node.right);
            parents.push(i);
        }
    }
    const sums = nodes.map(node => node.val);
    for (let i = nodes.length - 1; i > 0; i--) {
        const parent = parents[i];
        sums[parent] += sums[i];
    }
    return sums;
}
