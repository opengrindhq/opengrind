function hasZeroSumSubarray(nums) {
    const seen = new Set([0]);  // the total before any number
    let total = 0;
    for (const x of nums) {
        total += x;
        if (seen.has(total)) return true;  // the numbers since then add up to 0
        seen.add(total);
    }
    return false;
}
