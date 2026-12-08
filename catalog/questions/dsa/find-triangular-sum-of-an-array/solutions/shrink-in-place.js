function triangularSum(nums) {
    let length = nums.length;
    while (length > 1) {
        // Left to right: nums[i + 1] is still the old value when nums[i] is written.
        for (let i = 0; i + 1 < length; i++) {
            nums[i] = (nums[i] + nums[i + 1]) % 10;
        }
        length--;
    }
    return nums[0];
}
