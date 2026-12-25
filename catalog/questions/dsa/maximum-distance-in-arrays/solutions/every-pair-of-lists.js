function maxDistance(arrays) {
    let best = 0;
    const m = arrays.length;
    for (let i = 0; i < m; i++) {
        const a = arrays[i];
        for (let j = i + 1; j < m; j++) {
            const b = arrays[j];
            // Both lists are sorted, so the farthest pair is one list's last value and the other's first.
            const oneWay = Math.abs(a[a.length - 1] - b[0]);
            const otherWay = Math.abs(b[b.length - 1] - a[0]);
            best = Math.max(best, oneWay, otherWay);
        }
    }
    return best;
}
