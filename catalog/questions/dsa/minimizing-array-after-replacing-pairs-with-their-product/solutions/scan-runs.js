function minArrayLength(nums, k) {
    if (nums.includes(0)) return 1;
    let groups = 1;
    let product = nums[0];
    for (let i = 1; i < nums.length; i++) {
        if (product * nums[i] <= k) {
            product *= nums[i];
        } else {
            groups++;
            product = nums[i];
        }
    }
    return groups;
}
