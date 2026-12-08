function findUnpaired(nums, k) {
    const present = new Set(nums);
    for (const x of nums) {
        if (!present.has(x ^ k)) return x;
    }
    return -1;
}
