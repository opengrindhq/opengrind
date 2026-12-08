function findPivotElement(nums) {
    const n = nums.length;
    const suffixMin = new Array(n + 1);
    suffixMin[n] = Infinity;
    for (let i = n - 1; i >= 0; i--) suffixMin[i] = Math.min(nums[i], suffixMin[i + 1]);
    let leftMax = -Infinity;
    for (let i = 0; i < n; i++) {
        if (leftMax < nums[i] && nums[i] < suffixMin[i + 1]) return i;
        leftMax = Math.max(leftMax, nums[i]);
    }
    return -1;
}
