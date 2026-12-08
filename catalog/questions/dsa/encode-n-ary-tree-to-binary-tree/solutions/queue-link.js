function encodeNary(tokens) {
    const rootLabel = tokens[0];
    const nodes = new Map();
    nodes.set(rootLabel, new TreeNode(rootLabel));
    const order = [rootLabel];
    let pos = 1;
    for (let qi = 0; qi < order.length; qi++) {
        const parent = order[qi];
        const children = [];
        while (tokens[pos] !== -1) children.push(tokens[pos++]);
        pos++;
        if (children.length === 0) continue;
        for (const c of children) nodes.set(c, new TreeNode(c));
        nodes.get(parent).left = nodes.get(children[0]);
        for (let i = 0; i + 1 < children.length; i++) nodes.get(children[i]).right = nodes.get(children[i + 1]);
        for (const c of children) order.push(c);
    }
    return nodes.get(rootLabel);
}
