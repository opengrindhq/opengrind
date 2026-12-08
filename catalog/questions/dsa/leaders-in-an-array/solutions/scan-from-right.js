function leaders(nums) {
    const result = [];
    let best = null;
    for (let i = nums.length - 1; i >= 0; i--) {
        if (best === null || nums[i] > best) {
            result.push(nums[i]);
            best = nums[i];
        }
    }
    return result.reverse();
}
