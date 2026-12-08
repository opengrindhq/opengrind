function maxItemsUnderBudget(costs, types, budget, fee) {
    const countWithin = (sorted, limit) => {
        let total = 0;
        let count = 0;
        for (const cost of sorted) {
            if (total + cost > limit) break;
            total += cost;
            count++;
        }
        return count;
    };
    const zeroCosts = [];
    for (let i = 0; i < costs.length; i++) {
        if (types[i] === 0) zeroCosts.push(costs[i]);
    }
    zeroCosts.sort((a, b) => a - b);
    let best = countWithin(zeroCosts, budget);
    const room = budget - fee;
    if (room >= 0) {
        const all = [...costs].sort((a, b) => a - b);
        best = Math.max(best, countWithin(all, room));
    }
    return best;
}
