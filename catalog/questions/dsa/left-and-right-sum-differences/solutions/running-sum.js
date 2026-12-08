function leftRightDifference(nums) {
    let total = 0;
    for (let i = 0; i < nums.length; i++) {
        total += nums[i];
    }
    let leftSum = 0;
    const ans = new Array(nums.length);
    for (let i = 0; i < nums.length; i++) {
        const rightSum = total - leftSum - nums[i];
        ans[i] = Math.abs(leftSum - rightSum);
        leftSum += nums[i];
    }
    return ans;
}
