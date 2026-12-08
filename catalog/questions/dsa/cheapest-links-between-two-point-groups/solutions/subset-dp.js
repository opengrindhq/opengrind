function connectTwoGroups(cost) {
    const cols = cost[0].length;
    const size = 1 << cols;
    let best = new Array(size).fill(Infinity);
    best[0] = 0;
    for (const row of cost) {
        const cheapest = Math.min(...row);
        const linked = new Array(size).fill(Infinity);
        for (let j = 0; j < cols; j++) {
            const bit = 1 << j;
            for (let mask = 0; mask < size; mask++) {
                if (mask & bit) continue;
                const start = Math.min(best[mask], linked[mask]);
                if (start + row[j] < linked[mask | bit]) linked[mask | bit] = start + row[j];
            }
        }
        best = best.map((value, mask) => Math.min(value + cheapest, linked[mask]));
    }
    return best[size - 1];
}
