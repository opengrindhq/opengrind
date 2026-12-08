function countRectangles(points) {
    const columns = new Map();
    for (const [x, y] of points) {
        if (!columns.has(x)) columns.set(x, []);
        columns.get(x).push(y);
    }
    const pairCounts = new Map();
    for (const ys of columns.values()) {
        ys.sort((a, b) => a - b);
        for (let i = 0; i < ys.length; i++) {
            for (let j = i + 1; j < ys.length; j++) {
                const key = ys[i] * 10001 + ys[j];
                pairCounts.set(key, (pairCounts.get(key) || 0) + 1);
            }
        }
    }
    let total = 0;
    for (const c of pairCounts.values()) total += c * (c - 1) / 2;
    return total;
}
