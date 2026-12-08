function maximumTotalCost(nums) {
    let bestEven = 0, bestOdd = -Infinity;
    let alt = 0, best = 0;
    for (let i = 0; i < nums.length; i++) {
        const altNext = alt + (i % 2 === 0 ? nums[i] : -nums[i]);
        best = Math.max(altNext + bestEven, bestOdd - altNext);
        const j = i + 1;
        if (j % 2 === 0) bestEven = Math.max(bestEven, best - altNext);
        else bestOdd = Math.max(bestOdd, best + altNext);
        alt = altNext;
    }
    return best;
}
