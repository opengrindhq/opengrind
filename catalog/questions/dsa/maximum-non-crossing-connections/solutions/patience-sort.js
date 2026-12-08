function maxConnections(a, b) {
    const order = a.map((_, i) => i).sort((x, y) => a[x] - a[y]);
    const tails = [];
    for (const i of order) {
        const v = b[i];
        let lo = 0, hi = tails.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tails[mid] < v) lo = mid + 1;
            else hi = mid;
        }
        if (lo === tails.length) tails.push(v);
        else tails[lo] = v;
    }
    return tails.length;
}
