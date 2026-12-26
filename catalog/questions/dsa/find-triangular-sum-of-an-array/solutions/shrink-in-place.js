function triangularSum(nums) {
    let length = nums.length;
    while (length > 1) {
        // Left to right: nums[i + 1] is still the old value when nums[i] is written.
        for (let i = 0; i + 1 < length; i++) {
            const left = nums[i];
            const right = nums[i + 1];
            const total = left + right;
            const digit = total % 10;
            nums[i] = digit;
        }
        length--;
    }
    return nums[0];
}
