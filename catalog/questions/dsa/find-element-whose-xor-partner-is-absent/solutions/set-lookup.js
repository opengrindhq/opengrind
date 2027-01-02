function findUnpaired(nums, k) {
    const present = new Set(nums);
    for (let i = 0; i < nums.length; i++) {
        const partner = nums[i] ^ k;
        if (!present.has(partner)) return nums[i];
    }
    return -1;
}
