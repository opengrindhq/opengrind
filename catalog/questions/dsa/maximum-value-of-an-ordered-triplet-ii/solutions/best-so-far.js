function maximumTripletValue(nums) {
    let best = 0, bestDiff = 0, largest = 0;
    for (const x of nums) {
        best = Math.max(best, bestDiff * x);
        bestDiff = Math.max(bestDiff, largest - x);
        largest = Math.max(largest, x);
    }
    return best;
}
