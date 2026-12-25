function treeQueries(root, queries) {
    // Parents come before children in this order.
    const order = [];
    const depth = new Map([[root, 0]]);
    for (let head = 0, queue = [root]; head < queue.length; head++) {
        const node = queue[head];
        order.push(node);
        for (const child of [node.left, node.right]) {
            if (child) {
                depth.set(child, depth.get(node) + 1);
                queue.push(child);
            }
        }
    }

    const height = new Map();
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        let h = 0;
        for (const child of [node.left, node.right]) if (child) h = Math.max(h, height.get(child) + 1);
        height.set(node, h);
    }

    // best: for each node, the greatest depth still in the tree once its subtree is removed.
    const best = new Map([[root, -1]]);
    for (const node of order) {
        const d = depth.get(node);
        const above = best.get(node); // what stays when `node` itself goes also stays when only a child goes
        for (const [child, other] of [[node.left, node.right], [node.right, node.left]]) {
            if (!child) continue;
            const h = other ? height.get(other) : -1; // no other side: only `node` itself is left
            const via = d + 1 + h;
            const kept = Math.max(above, via);
            best.set(child, kept);
        }
    }

    const byValue = new Map(order.map((node) => [node.val, node]));
    return queries.map((q) => best.get(byValue.get(q)));
}
