function runningSum(nums) {
    const result = [];
    for (let i = 0; i < nums.length; i++) {
        let total = 0; // start again from position 0
        for (let j = 0; j <= i; j++) {
            total += nums[j];
        }
        result.push(total);
    }
    return result;
}
