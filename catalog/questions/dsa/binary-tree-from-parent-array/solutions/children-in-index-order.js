function buildTree(parent) {
    const n = parent.length;
    const nodes = [];
    const kids = [];
    for (let i = 0; i < n; i++) {
        nodes.push(new TreeNode(i));
        kids.push([]);
    }
    let root = 0;
    for (let i = 0; i < n; i++) {
        if (parent[i] === -1) root = i;
        else kids[parent[i]].push(i);
    }
    for (let p = 0; p < n; p++) {
        if (kids[p].length > 0) nodes[p].left = nodes[kids[p][0]];
        if (kids[p].length > 1) nodes[p].right = nodes[kids[p][1]];
    }
    return nodes[root];
}
