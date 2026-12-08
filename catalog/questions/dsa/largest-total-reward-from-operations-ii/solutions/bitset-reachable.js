function maxTotalReward(rewardValues) {
    // Bit s is set when a total of s can be reached. BigInt keeps every bit exact.
    let reach = 1n;
    const values = [...new Set(rewardValues)].sort((a, b) => a - b);
    for (const v of values) {
        const big = BigInt(v);
        const below = (1n << big) - 1n;  // the totals below v can take v
        reach |= (reach & below) << big;
    }
    return reach.toString(2).length - 1;
}
