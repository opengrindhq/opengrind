function arrayChange(nums, operations) {
    for (const [oldValue, newValue] of operations) {
        for (let i = 0; i < nums.length; i++) {
            if (nums[i] === oldValue) {
                nums[i] = newValue;
                break;
            }
        }
    }
    return nums;
}
