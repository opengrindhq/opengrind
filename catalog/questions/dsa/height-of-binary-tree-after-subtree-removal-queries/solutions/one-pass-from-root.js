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

    const best = new Map([[root, -1]]);
    for (const node of order) {
        for (const [child, other] of [[node.left, node.right], [node.right, node.left]]) {
            if (!child) continue;
            let via = depth.get(node);
            if (other) via = Math.max(via, depth.get(node) + 1 + height.get(other));
            best.set(child, Math.max(best.get(node), via));
        }
    }

    const byValue = new Map(order.map((node) => [node.val, node]));
    return queries.map((q) => best.get(byValue.get(q)));
}
