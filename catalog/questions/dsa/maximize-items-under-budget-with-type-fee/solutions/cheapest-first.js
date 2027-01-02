function maxItemsUnderBudget(costs, types, budget, fee) {
    const countWithin = (ordered, limit) => {
        let total = 0;
        let count = 0;
        for (const cost of ordered) {
            const after = total + cost;
            if (after > limit) break; // every later item costs at least as much
            total = after;
            count++;
        }
        return count;
    };
    const zeros = [];
    for (let i = 0; i < costs.length; i++) {
        if (types[i] === 0) zeros.push(costs[i]);
    }
    zeros.sort((a, b) => a - b);
    const items = [...costs].sort((a, b) => a - b);
    const room = budget - fee;

    // No type-1 item: only the type-0 items are in play, with the whole budget.
    const without = countWithin(zeros, budget);
    // The fee is paid: any mix of items may be used, with what the fee leaves.
    const paying = room >= 0 ? countWithin(items, room) : 0;
    return Math.max(without, paying);
}
