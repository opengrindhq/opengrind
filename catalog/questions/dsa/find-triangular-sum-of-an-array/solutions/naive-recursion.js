function triangularSum(nums) {
    const rounds = nums.length - 1;

    // The entry at this index after `level` rounds, found with no saved results.
    function value(level, index) {
        if (level === 0) return nums[index];
        const left = value(level - 1, index);
        const right = value(level - 1, index + 1);
        const total = left + right;
        const digit = total % 10;
        return digit;
    }

    return value(rounds, 0);
}
