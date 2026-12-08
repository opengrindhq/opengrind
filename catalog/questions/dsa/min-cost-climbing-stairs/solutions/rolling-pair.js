function minCostClimbingStairs(cost) {
    let belowTwo = 0, belowOne = 0;
    for (let i = 2; i <= cost.length; i++) {
        // The cheapest total to reach step i comes from the step below it or the one below that.
        const next = Math.min(belowOne + cost[i - 1], belowTwo + cost[i - 2]);
        belowTwo = belowOne;
        belowOne = next;
    }
    return belowOne;
}
