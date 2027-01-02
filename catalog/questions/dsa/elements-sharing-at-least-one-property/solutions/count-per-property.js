function sharedPropertyIds(elements) {
    const counts = [new Map(), new Map(), new Map()];
    for (const row of elements) {
        for (let p = 0; p < 3; p++) {
            counts[p].set(row[p + 1], (counts[p].get(row[p + 1]) || 0) + 1);
        }
    }
    const result = [];
    for (const row of elements) {
        for (let p = 0; p < 3; p++) {
            const count = counts[p].get(row[p + 1]);
            if (count > 1) {
                result.push(row[0]);
                break;
            }
        }
    }
    return result.sort((a, b) => a - b);
}
