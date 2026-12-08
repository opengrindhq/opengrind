function countKDifference(nums, k) {
    const freq = new Map();
    for (const x of nums) freq.set(x, (freq.get(x) || 0) + 1);
    let total = 0;
    for (const [value, count] of freq) {
        total += count * (freq.get(value + k) || 0);
    }
    return total;
}
