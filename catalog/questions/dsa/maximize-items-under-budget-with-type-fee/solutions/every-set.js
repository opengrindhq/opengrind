function maxItemsUnderBudget(costs, types, budget, fee) {
    // Try every set of items, and keep the largest count among the sets the budget covers.
    const n = costs.length;
    let best = 0;
    for (let mask = 0; mask < 2 ** n; mask++) {
        // Bit i of mask says whether item i is taken.
        const taken = [];
        let total = 0;
        let charge = 0;
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                taken.push(costs[i]);
                total += costs[i];
                if (types[i] === 1) charge = fee; // paid once, however many type-1 items are taken
            }
        }
        const paid = total + charge;
        if (paid <= budget && taken.length > best) {
            best = taken.length;
        }
    }
    return best;
}
