function minIncrements(values) {
    const finals = [values[0], values[0] + 1, values[0] + 2];
    let costs = [0, 1, 2];
    for (let i = 1; i < values.length; i++) {
        const x = values[i];
        const newCosts = [];
        for (let r = 0; r < 3; r++) {
            let best = 1000000000;
            for (let s = 0; s < 3; s++) {
                if (finals[s] !== x + r) best = Math.min(best, costs[s]);
            }
            newCosts.push(best + r);
        }
        for (let r = 0; r < 3; r++) finals[r] = x + r;
        costs = newCosts;
    }
    return Math.min(costs[0], costs[1], costs[2]);
}
