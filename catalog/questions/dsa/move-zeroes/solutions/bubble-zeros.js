function moveZeroes(nums) {
    // After each walk, the place at last is settled.
    for (let last = nums.length - 1; last > 0; last--) {
        for (let i = 0; i < last; i++) {
            const right = i + 1;
            if (nums[i] === 0 && nums[right] !== 0) {
                [nums[i], nums[right]] = [nums[right], nums[i]];
            }
        }
    }
}
