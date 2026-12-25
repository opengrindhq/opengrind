function leftRightDifference(nums) {
    let total = 0;
    for (const x of nums) {
        total += x;
    }
    let leftSum = 0;
    const ans = new Array(nums.length);
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        // The right sum is what remains of the total without the left sum and this number.
        const rightSum = total - leftSum - x;
        const difference = Math.abs(leftSum - rightSum);
        ans[i] = difference;
        leftSum += x;
    }
    return ans;
}
