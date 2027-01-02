function maximumTotalCost(nums) {
    let bestEven = 0;          // best head start among the even cuts
    let bestOdd = -Infinity;   // no odd cut yet
    let alt = 0;               // running sum with signs + - + - from index 0
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        alt += i % 2 === 0 ? nums[i] : -nums[i];
        const fromEven = alt + bestEven;
        const fromOdd = bestOdd - alt;
        best = Math.max(fromEven, fromOdd);
        const cut = i + 1;
        if (cut % 2 === 0) {
            const headStart = best - alt;
            bestEven = Math.max(bestEven, headStart);
        } else {
            const headStart = best + alt;
            bestOdd = Math.max(bestOdd, headStart);
        }
    }
    return best;
}
