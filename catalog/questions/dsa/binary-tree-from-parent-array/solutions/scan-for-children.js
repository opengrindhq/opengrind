function buildTree(parent) {
    const n = parent.length;
    const nodes = [];
    for (let i = 0; i < n; i++) nodes.push(new TreeNode(i));
    let root = 0;
    for (let p = 0; p < n; p++) {
        if (parent[p] === -1) root = p;
        const kids = [];
        for (let i = 0; i < n; i++) {  // read the whole list to find who names p
            if (parent[i] === p) kids.push(i);
        }
        if (kids.length > 0) nodes[p].left = nodes[kids[0]];
        if (kids.length > 1) nodes[p].right = nodes[kids[1]];
    }
    return nodes[root];
}
