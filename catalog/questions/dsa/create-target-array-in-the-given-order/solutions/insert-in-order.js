function createTargetArray(nums, index) {
    const target = [];
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i], pos = index[i];
        // Everything from pos onward moves one place right, then value goes in.
        target.splice(pos, 0, value);
    }
    return target;
}
