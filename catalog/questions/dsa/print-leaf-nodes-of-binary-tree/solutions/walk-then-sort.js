function printLeafNodes(tree) {
    const n = tree.length;
    // Each waiting node is [column, depth, value]. Parents take the next two entries as children.
    const queue = [[0, 0, tree[0]]];
    let head = 0;
    const leaves = [];
    let pos = 1;
    while (head < queue.length) {
        const [col, depth, value] = queue[head++];
        const left = pos < n ? tree[pos] : -1;
        const right = pos + 1 < n ? tree[pos + 1] : -1;
        pos += 2;
        if (left === -1 && right === -1) leaves.push([col, depth, value]);
        if (left !== -1) queue.push([col - 1, depth + 1, left]);
        if (right !== -1) queue.push([col + 1, depth + 1, right]);
    }
    leaves.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2]);
    const result = [];
    for (const leaf of leaves) result.push(leaf[2]);
    return result;
}
