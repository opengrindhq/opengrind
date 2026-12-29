function mergeSimilarItems(items1, items2) {
    const items = [...items1, ...items2];
    const totals = new Map();
    for (const [value, weight] of items) {
        const before = totals.get(value) ?? 0;
        const total = before + weight;
        totals.set(value, total);
    }
    const order = [...totals.keys()].sort((a, b) => a - b);
    const result = [];
    for (const key of order) {
        const kept = totals.get(key);
        result.push([key, kept]);
    }
    return result;
}
