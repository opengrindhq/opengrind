function minDifference(nums) {
    const n = nums.length;
    if (n <= 4) return 0; // at most one value is left unchanged
    const values = [...nums].sort((a, b) => a - b);
    let best = values[n - 1] - values[0];
    for (let bottom = 0; bottom < 4; bottom++) {
        const top = 3 - bottom; // the moves not used at the bottom are used at the top
        const last = n - 1 - top;
        const low = values[bottom];
        const high = values[last];
        const gap = high - low;
        best = Math.min(best, gap);
    }
    return best;
}
