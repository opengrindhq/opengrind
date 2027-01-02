function findUnpaired(nums, k) {
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        const partner = nums[i] ^ k;
        let j = 0;
        while (j < n && nums[j] !== partner) j++;
        if (j === n) return nums[i];
    }
    return -1;
}
