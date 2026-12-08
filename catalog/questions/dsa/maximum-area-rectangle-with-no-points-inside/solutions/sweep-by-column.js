function maxRectangleArea(x_coord, y_coord) {
    const n = x_coord.length;
    const ys = [...new Set(y_coord)].sort((p, q) => p - q);
    const pos = new Map();
    ys.forEach((y, i) => pos.set(y, i));
    let size = 1;
    while (size < ys.length) size *= 2;
    // tree holds, for each range of heights, the latest x line where a point sat there (-1 for none).
    const tree = new Array(2 * size).fill(-1);
    const last = new Array(ys.length).fill(-1);
    const order = Array.from({ length: n }, (_, k) => k);
    order.sort((a, b) => x_coord[a] - x_coord[b] || y_coord[a] - y_coord[b]);
    let best = -1;
    let i = 0;
    while (i < n) {
        const X = x_coord[order[i]];
        let j = i;
        while (j < n && x_coord[order[j]] === X) j++;
        for (let t = i; t + 1 < j; t++) {
            const a = order[t], b = order[t + 1];
            const ia = pos.get(y_coord[a]), ib = pos.get(y_coord[b]);
            const left = last[ia];
            if (left < 0 || last[ib] !== left) continue;
            let top = -1;
            let lo = ia + 1 + size, hi = ib + size;
            while (lo < hi) {
                if (lo & 1) top = Math.max(top, tree[lo++]);
                if (hi & 1) top = Math.max(top, tree[--hi]);
                lo >>= 1;
                hi >>= 1;
            }
            if (top >= left) continue;
            best = Math.max(best, (X - left) * (y_coord[b] - y_coord[a]));
        }
        for (let t = i; t < j; t++) {
            const idx = pos.get(y_coord[order[t]]);
            last[idx] = X;
            for (let node = idx + size; node > 0; node >>= 1) tree[node] = X;
        }
        i = j;
    }
    return best;
}
