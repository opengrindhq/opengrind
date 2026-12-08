function maxProduct(root) {
    // Breadth-first order: every parent comes before its children.
    const nodes = [root];
    const parent = [-1];
    for (let i = 0; i < nodes.length; i++) {
        const node = nodes[i];
        if (node.left !== null) {
            nodes.push(node.left);
            parent.push(i);
        }
        if (node.right !== null) {
            nodes.push(node.right);
            parent.push(i);
        }
    }
    // Going backwards, each node's piece is complete before it is added into its parent's.
    const sums = nodes.map((node) => node.val);
    for (let j = nodes.length - 1; j > 0; j--) sums[parent[j]] += sums[j];
    const total = sums[0];

    // Products can pass 2^53, so compare them as BigInts.
    let best = 0n;
    for (let j = 1; j < nodes.length; j++) {
        const product = BigInt(sums[j]) * BigInt(total - sums[j]);
        if (product > best) best = product;
    }
    return Number(best % 1000000007n);
}
