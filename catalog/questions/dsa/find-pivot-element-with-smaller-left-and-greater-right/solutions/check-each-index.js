function findPivot(nums) {
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        const x = nums[i];
        let leftMax = -1; // an empty left side passes, since every value is at least 0
        for (let j = 0; j < i; j++) {
            leftMax = Math.max(leftMax, nums[j]);
        }
        let rightMin = Infinity; // an empty right side passes
        for (let j = i + 1; j < n; j++) {
            rightMin = Math.min(rightMin, nums[j]);
        }
        if (leftMax < x && x < rightMin) {
            return x;
        }
    }
    return -1;
}
