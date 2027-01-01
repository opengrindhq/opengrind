function equalSideHeights(values) {
    if (values[0] === -1) return true;
    const parent = new Array(values.length).fill(-1);
    const order = [0];
    let head = 0, nxt = 1;
    while (head < order.length) {
        const node = order[head++];
        for (const entry of [nxt, nxt + 1]) {
            if (values[entry] !== -1) {
                parent[entry] = node;
                order.push(entry);
            }
        }
        nxt += 2;
    }

    let leftHeight = 0, rightHeight = 0;
    for (const bottom of order.slice(1)) {
        let top = bottom;
        let depth = 1;
        while (parent[top] !== 0) {
            top = parent[top];
            depth++;
        }
        if (top === 1) leftHeight = Math.max(leftHeight, depth);
        else rightHeight = Math.max(rightHeight, depth);
    }
    return leftHeight === rightHeight;
}
