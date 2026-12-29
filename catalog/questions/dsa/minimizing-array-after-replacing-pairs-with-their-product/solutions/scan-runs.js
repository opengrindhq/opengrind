function minArrayLength(nums, k) {
    // Zero times anything is zero, so a zero can take in the whole array.
    if (nums.includes(0)) return 1;
    let groups = 1;
    let start = 0;  // where the current group begins
    let product = nums[0];
    for (let i = 1; i < nums.length; i++) {
        const joined = product * nums[i];
        if (joined <= k) {
            product = joined;
        } else {
            groups++;
            start = i;
            product = nums[i];
        }
    }
    return groups;
}
