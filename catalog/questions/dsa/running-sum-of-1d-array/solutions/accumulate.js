function runningSum(nums) {
    const result = [];
    let total = 0;
    for (const value of nums) {
        total += value;
        result.push(total);
    }
    return result;
}
