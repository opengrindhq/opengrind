function treeQueries(root, queries) {
    const order = [];
    const parent = new Map([[root, null]]);
    const depth = new Map([[root, 0]]);
    for (let head = 0, queue = [root]; head < queue.length; head++) {
        const node = queue[head];
        order.push(node);
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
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

    const byValue = new Map(order.map((node) => [node.val, node]));
    const answers = [];
    for (const q of queries) {
        // Walk from the removed node up to the root, taking the best branch at each ancestor.
        let child = byValue.get(q);
        let x = parent.get(child);
        let best = -1;
        while (x) {
            const other = x.left === child ? x.right : x.left;
            const d = depth.get(x);
            const h = other ? height.get(other) : -1; // no other side: only x itself is left
            const via = d + 1 + h;
            best = Math.max(best, via);
            child = x;
            x = parent.get(x);
        }
        answers.push(best);
    }
    return answers;
}
