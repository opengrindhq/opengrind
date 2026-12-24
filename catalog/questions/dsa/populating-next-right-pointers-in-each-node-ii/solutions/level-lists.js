function connect(root) {
    let depth = root ? [root] : [];
    while (depth.length) {
        for (let i = 0; i + 1 < depth.length; i++) {
            const a = depth[i];
            const b = depth[i + 1];
            a.next = b;
        }
        const below = [];
        for (const node of depth) {
            for (const child of [node.left, node.right]) {
                if (child) below.push(child);
            }
        }
        depth = below;
    }
    return root;
}
