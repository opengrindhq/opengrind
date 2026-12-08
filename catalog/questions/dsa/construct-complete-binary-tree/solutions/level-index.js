function constructCompleteTree(values) {
    const n = values.length;
    const nodes = values.map((v) => new TreeNode(v));
    for (let i = 0; i < n; i++) {
        if (2 * i + 1 < n) nodes[i].left = nodes[2 * i + 1];
        if (2 * i + 2 < n) nodes[i].right = nodes[2 * i + 2];
    }
    return nodes[0];
}
