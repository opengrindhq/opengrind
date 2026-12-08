function sumOfSquares(nums) {
    const n = nums.length;
    let total = 0;
    for (let position = 1; position <= n; position++) {
        if (n % position === 0) total += nums[position - 1] * nums[position - 1];
    }
    return total;
}
