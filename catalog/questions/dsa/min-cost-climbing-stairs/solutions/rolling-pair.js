function minCostClimbingStairs(cost) {
    // The least paid to stand two steps below and one step below the step being worked out.
    let belowTwo = 0, belowOne = 0;
    for (let i = 2; i <= cost.length; i++) {
        const fromOne = belowOne + cost[i - 1];
        const fromTwo = belowTwo + cost[i - 2];
        const total = Math.min(fromOne, fromTwo);
        belowTwo = belowOne;
        belowOne = total;
    }
    return belowOne;
}
