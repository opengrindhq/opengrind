function countRectangles(points) {
    const columns = new Map();
    for (const [x, y] of points) {
        if (!columns.has(x)) columns.set(x, []);
        columns.get(x).push(y);
    }
    // How many columns have a point at both heights, for each pair (low, high).
    const pairCounts = new Map();
    for (const ys of columns.values()) {
        ys.sort((a, b) => a - b);
        for (let i = 0; i < ys.length; i++) {
            for (let j = i + 1; j < ys.length; j++) {
                const low = ys[i], high = ys[j];
                // Heights are at most 10000, so this number is different for every pair.
                const key = low * 10001 + high;
                pairCounts.set(key, (pairCounts.get(key) || 0) + 1);
            }
        }
    }
    let total = 0;
    for (const shared of pairCounts.values()) {
        // Any two of the columns that share these heights make a rectangle.
        const rectangles = shared * (shared - 1) / 2;
        total += rectangles;
    }
    return total;
}
