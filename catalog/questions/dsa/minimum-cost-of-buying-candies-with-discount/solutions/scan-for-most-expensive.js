function minimumCost(cost) {
    const n = cost.length;
    const taken = new Array(n).fill(false);
    let total = 0;
    for (let i = 0; i < n; i++) {
        // Scan the whole row for the most expensive candy still left.
        let best = -1;
        for (let j = 0; j < n; j++) {
            if (!taken[j] && (best === -1 || cost[j] > cost[best])) {
                best = j;
            }
        }
        taken[best] = true;
        const price = cost[best];
        const spot = i % 3;  // its place in the deal: 0 and 1 are paid for, 2 is free
        if (spot !== 2) {
            total += price;
        }
    }
    return total;
}
