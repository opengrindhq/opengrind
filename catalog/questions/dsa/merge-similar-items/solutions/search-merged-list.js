function mergeSimilarItems(items1, items2) {
    const items = [...items1, ...items2];
    const merged = [];
    for (const [value, weight] of items) {
        let place = 0;
        while (place < merged.length && merged[place][0] !== value) {
            place++;
        }
        if (place === merged.length) {
            merged.push([value, 0]);
        }
        merged[place][1] += weight;
    }
    return merged.sort((a, b) => a[0] - b[0]);
}
