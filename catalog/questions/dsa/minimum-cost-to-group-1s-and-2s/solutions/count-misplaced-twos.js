function minCost(values) {
    let ones = 0;
    for (const v of values) if (v === 1) ones++;
    let seen = 0, cost = 0;
    for (const v of values) {
        if (v === 0) continue;
        if (seen === ones) break;
        if (v === 2) cost++;
        seen++;
    }
    return cost;
}
