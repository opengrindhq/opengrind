function findPivotElement(nums) {
    const n = nums.length;
    // suffixMin[j] is the smallest value from index j to the end. The extra slot stands for "nothing after".
    const suffixMin = new Array(n + 1);
    suffixMin[n] = Infinity;
    for (let j = n - 1; j >= 0; j--) {
        const nextMin = suffixMin[j + 1]; // smallest value after index j
        suffixMin[j] = Math.min(nums[j], nextMin);
    }
    let leftMax = -Infinity; // biggest value before index i
    for (let i = 0; i < n; i++) {
        const x = nums[i];
        const rightMin = suffixMin[i + 1]; // smallest value after index i
        if (leftMax < x && x < rightMin) return i;
        leftMax = Math.max(leftMax, x);
    }
    return -1;
}
