function equalSideHeights(values) {
    if (values[0] === -1) return true;
    const n = values.length;
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(-1);
    const order = [0];
    let head = 0, nxt = 1;
    while (head < order.length) {
        const node = order[head++];
        const leftEntry = nxt;
        const rightEntry = nxt + 1;
        nxt += 2;
        if (values[leftEntry] !== -1) { left[node] = leftEntry; order.push(leftEntry); }
        if (values[rightEntry] !== -1) { right[node] = rightEntry; order.push(rightEntry); }
    }

    const heights = [];
    for (const start of [left[0], right[0]]) {
        let count = 0;
        let below = start === -1 ? [] : [start];
        while (below.length > 0) {
            const layer = below;
            count++;
            below = [];
            for (const x of layer) {
                if (left[x] !== -1) below.push(left[x]);
                if (right[x] !== -1) below.push(right[x]);
            }
        }
        heights.push(count);
    }
    return heights[0] === heights[1];
}
