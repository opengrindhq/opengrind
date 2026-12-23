function pivotIndex(nums) {
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        let left = 0;
        for (let j = 0; j < i; j++) {
            left += nums[j];
        }
        let right = 0;
        for (let j = i + 1; j < n; j++) {
            right += nums[j];
        }
        // nums[i] itself is in neither total.
        if (left === right) {
            return i;
        }
    }
    return -1;
}
