function minPrefixDistinctSum(nums) {
    const freq = new Map();
    for (const x of nums) freq.set(x, (freq.get(x) || 0) + 1);
    const counts = [...freq.values()].sort((a, b) => b - a);
    const n = nums.length;
    let total = 0, placed = 0;
    for (const c of counts) {
        const counted = n - placed;
        total += counted;
        placed += c;
    }
    return total;
}
