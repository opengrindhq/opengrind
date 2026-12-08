function distanceK(root, target, k) {
    const parent = new Map([[root, null]]);
    const stack = [root];
    while (stack.length) {
        const node = stack.pop();
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
                stack.push(child);
            }
        }
    }

    const seen = new Set([target]);
    let layer = [target];
    for (let step = 0; step < k; step++) {
        const next = [];
        for (const node of layer) {
            for (const near of [node.left, node.right, parent.get(node)]) {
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
