function minDifference(nums) {
    if (nums.length <= 4) return 0;
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    let best = Infinity;
    for (let p = 0; p < 4; p++) {
        best = Math.min(best, values[n - 4 + p] - values[p]);
    }
    return best;
}
