function beautifulSubsets(nums, k) {
    const n = nums.length;
    let count = 0;
    // Each mask is one subset: bit i says whether position i is in it.
    for (let mask = 1; mask < (1 << n); mask++) {
        const picked = nums.filter((_, i) => (mask >> i) & 1);
        const clash = picked.some((a, i) => picked.slice(i + 1).some(b => Math.abs(a - b) === k));
        if (!clash) count++;
    }
    return count;
}
