function getSneakyNumbers(nums) {
    const seen = new Set();
    const sneaky = [];
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (seen.has(value)) {
            sneaky.push(value);
        } else {
            seen.add(value);
        }
    }
    return sneaky;
}
