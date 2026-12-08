function connect(root) {
    let level = root ? [root] : [];
    while (level.length > 0) {
        for (let i = 0; i + 1 < level.length; i++) level[i].next = level[i + 1];
        level = level.flatMap((n) => [n.left, n.right]).filter((c) => c);
    }
    return root;
}
