function maxEqualShare(boxes, k) {
    const first = new Map([[0, 0]]);
    let total = 0, best = -1;
    for (const x of boxes) {
        total += x;
        const r = total % k;
        if (first.has(r)) {
            best = Math.max(best, total - first.get(r));
        } else {
            first.set(r, total);
        }
    }
    return best >= 0 ? best / k : -1;
}
