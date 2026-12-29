function findPivot(nums) {
    const n = nums.length;
    // Smallest value at or after each index. The extra slot at n stands for an empty right side.
    const suffixMin = new Array(n + 1).fill(Infinity);
    for (let j = n - 1; j >= 0; j--) {
        suffixMin[j] = Math.min(nums[j], suffixMin[j + 1]);
    }
    let leftMax = -1; // an empty left side passes, since every value is at least 0
    for (let i = 0; i < n; i++) {
        const x = nums[i];
        const rightMin = suffixMin[i + 1];
        if (leftMax < x && x < rightMin) {
            return x;
        }
        leftMax = Math.max(leftMax, x);
    }
    return -1;
}
