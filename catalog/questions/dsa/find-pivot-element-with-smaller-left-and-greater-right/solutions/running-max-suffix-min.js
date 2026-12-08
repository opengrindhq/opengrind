function findPivot(nums) {
    const n = nums.length;
    const suffixMin = new Array(n + 1);
    suffixMin[n] = Infinity;
    for (let i = n - 1; i >= 0; i--) {
        suffixMin[i] = Math.min(nums[i], suffixMin[i + 1]);
    }
    let leftMax = -1;
    for (let i = 0; i < n; i++) {
        const x = nums[i];
        if (leftMax < x && x < suffixMin[i + 1]) {
            return x;
        }
        leftMax = Math.max(leftMax, x);
    }
    return -1;
}
