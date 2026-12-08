function hasZeroSumSubarray(nums) {
    const seen = new Set([0]);
    let total = 0;
    for (const x of nums) {
        total += x;
        if (seen.has(total)) return true;
        seen.add(total);
    }
    return false;
}
