function arrayChange(nums, operations) {
    const position = new Map();
    nums.forEach((value, i) => position.set(value, i));
    for (const [oldValue, newValue] of operations) {
        const i = position.get(oldValue);
        position.delete(oldValue);
        nums[i] = newValue;
        position.set(newValue, i);
    }
    return nums;
}
