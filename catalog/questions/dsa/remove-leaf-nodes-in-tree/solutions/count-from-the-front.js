function removeLeaves(tree) {
    // Nodes are numbered in the order the list names them. Node u's entry is its child count and its children's values.
    const value = [tree[0]];
    const depth = [0];
    const levels = [];
    for (let u = 0; u < value.length; u++) {
        const node = value[u];
        // Entries have different lengths, so step over the u entries before this one.
        let pos = 1;
        for (let k = 0; k < u; k++) pos += 1 + tree[pos];
        const count = tree[pos];
        for (let j = 0; j < count; j++) {
            value.push(tree[pos + 1 + j]);
            depth.push(depth[u] + 1);
        }
        // A count of 0 is a leaf, so it is left out.
        if (count > 0) {
            if (depth[u] === levels.length) levels.push([]);
            levels[depth[u]].push(node);
        }
    }
    return levels;
}
