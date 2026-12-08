function mergeSimilarItems(items1, items2) {
    const totals = new Map();
    for (const [value, weight] of [...items1, ...items2]) {
        totals.set(value, (totals.get(value) || 0) + weight);
    }
    return [...totals.entries()]
        .sort((a, b) => a[0] - b[0])
        .map(([value, weight]) => [value, weight]);
}
