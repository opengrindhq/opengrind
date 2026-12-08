function equalSideHeights(values) {
    if (values[0] === -1) return true;
    const n = values.length;
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(-1);
    const order = [0];
    let head = 0, nxt = 1;
    while (head < order.length) {
        const node = order[head++];
        if (values[nxt] !== -1) { left[node] = nxt; order.push(nxt); }
        nxt++;
        if (values[nxt] !== -1) { right[node] = nxt; order.push(nxt); }
        nxt++;
    }
    const levels = (start) => {
        if (start === -1) return 0;
        let count = 0;
        let frontier = [start];
        while (frontier.length > 0) {
            count++;
            const next = [];
            for (const x of frontier) {
                if (left[x] !== -1) next.push(left[x]);
                if (right[x] !== -1) next.push(right[x]);
            }
            frontier = next;
        }
        return count;
    };
    return levels(left[0]) === levels(right[0]);
}
