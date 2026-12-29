function constructCompleteTree(values) {
    const n = values.length;
    const nodes = values.map((v) => new TreeNode(v));
    for (let i = 0; i < n; i++) {
        const left = 2 * i + 1;  // position i's children, when those positions exist
        const right = 2 * i + 2;
        if (left < n) nodes[i].left = nodes[left];
        if (right < n) nodes[i].right = nodes[right];
    }
    return nodes[0];
}
