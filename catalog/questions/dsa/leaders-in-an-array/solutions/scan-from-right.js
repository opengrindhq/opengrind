function leaders(nums) {
    const result = [];
    let maxRight = null;
    for (let i = nums.length - 1; i >= 0; i--) {
        if (maxRight === null || nums[i] > maxRight) {
            result.push(nums[i]);
            maxRight = nums[i];
        }
    }
    result.reverse();
    return result;
}
