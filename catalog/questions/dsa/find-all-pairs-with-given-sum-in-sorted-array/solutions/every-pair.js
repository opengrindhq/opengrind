function findPairsWithSum(nums, target) {
    const result = [];
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const total = nums[i] + nums[j];
            if (total === target) result.push([nums[i], nums[j]]);
        }
    }
    return result;
}
