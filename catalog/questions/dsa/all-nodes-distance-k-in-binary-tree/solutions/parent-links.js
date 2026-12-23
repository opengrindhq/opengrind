function distanceK(root, target, k) {
    const parent = new Map([[root, null]]);
    const stack = [root];
    while (stack.length) {
        const current = stack.pop();
        for (const child of [current.left, current.right]) {
            if (child) {
                parent.set(child, current);
                stack.push(child);
            }
        }
    }

    const seen = new Set([target]);
    let layer = [target];
    for (let steps = 1; steps <= k; steps++) {
        const next = [];
        for (const node of layer) {
            const above = parent.get(node);
            for (const near of [node.left, node.right, above]) {
                if (near && !seen.has(near)) {
                    seen.add(near);
                    next.push(near);
                }
            }
        }
        layer = next;
    }
    return layer.map((node) => node.val);
}
