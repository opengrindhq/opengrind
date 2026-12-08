function subarraySum(nums, k) {
    // seen.get(t) is how many times the running total t has come up; the empty start counts once.
    const seen = new Map([[0, 1]]);
    let total = 0, count = 0;
    for (const x of nums) {
        total += x;
        count += seen.get(total - k) || 0;
        seen.set(total, (seen.get(total) || 0) + 1);
    }
    return count;
}
