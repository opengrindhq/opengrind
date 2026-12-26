function sumOfSquares(nums) {
    const n = nums.length;
    let total = 0;
    for (let position = 1; position <= n; position++) {
        const value = nums[position - 1];
        const remainder = n % position;
        if (remainder === 0) total += value * value;
    }
    return total;
}
