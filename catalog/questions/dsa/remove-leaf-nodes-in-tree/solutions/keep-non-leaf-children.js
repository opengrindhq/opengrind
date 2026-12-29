function removeLeaves(tree) {
    const value = [tree[0]];
    const children = [[]];
    let pos = 1;
    for (let u = 0; u < value.length; u++) {
        const count = tree[pos++];
        for (let j = 0; j < count; j++) {
            value.push(tree[pos++]);
            children.push([]);
            children[u].push(value.length - 1);
        }
    }
    const levels = [];
    if (children[0].length === 0) return levels;
    let level = [0];
    while (level.length > 0) {
        levels.push(level.map(u => value[u]));
        const next = [];
        for (const parent of level) {
            for (const c of children[parent]) {
                if (children[c].length > 0) next.push(c);
            }
        }
        level = next;
    }
    return levels;
}
