function smallestEqual(nums) {
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        const remainder = i % 10;
        if (remainder === value) return i;
    }
    return -1;
}
