function connectTwoGroups(cost) {
    const size = 1 << cost[0].length;
    // best[mask]: least total so far, with every second-group point in mask linked (others may be too)
    let best = new Array(size).fill(Infinity);
    best[0] = 0;
    for (const row of cost) {
        // linked[mask]: the same, once this first-group point has a link of its own
        const linked = new Array(size).fill(Infinity);
        for (let j = 0; j < row.length; j++) {
            for (let mask = 0; mask < size; mask++) {
                const start = Math.min(best[mask], linked[mask]);
                if ((mask >> j) & 1 || start === Infinity) continue;
                const into = mask | (1 << j);
                const total = start + row[j];
                linked[into] = Math.min(linked[into], total);
            }
        }
        // a point that adds no new link to the mask still pays for its cheapest link
        const price = Math.min(...row);
        for (let mask = 0; mask < size; mask++) {
            linked[mask] = Math.min(linked[mask], best[mask] + price);
        }
        best = linked;
    }
    return best[size - 1];
}
