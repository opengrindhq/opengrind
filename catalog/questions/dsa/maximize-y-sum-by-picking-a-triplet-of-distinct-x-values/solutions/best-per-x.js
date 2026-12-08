function maxYSum(x, y) {
    const best = new Map();
    for (let i = 0; i < x.length; i++) {
        if (!best.has(x[i]) || y[i] > best.get(x[i])) best.set(x[i], y[i]);
    }
    if (best.size < 3) return -1;
    const values = [...best.values()].sort((a, b) => b - a);
    return values[0] + values[1] + values[2];
}
