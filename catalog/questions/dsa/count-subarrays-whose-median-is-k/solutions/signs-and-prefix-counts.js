function countSubarrays(nums, k) {
    const n = nums.length;
    const pos = nums.indexOf(k);
    // Each value above k counts +1, each below k counts -1, and k itself counts 0.
    // balance[i] is the total of the first i signs.
    const balance = new Array(n + 1).fill(0);
    let total = 0;
    for (let i = 0; i < n; i++) {
        let sign = 0;
        if (nums[i] > k) {
            sign = 1;
        } else if (nums[i] < k) {
            sign = -1;
        }
        total += sign;
        balance[i + 1] = total;
    }
    // A subarray that holds k starts at or before pos. Count the totals just before those starts.
    const starts = new Map();
    for (let left = 0; left <= pos; left++) {
        const before = balance[left];
        const times = (starts.get(before) || 0) + 1;
        starts.set(before, times);
    }
    // k is the median exactly when the signs inside add up to 0 or 1, so the total before is now or now - 1.
    let count = 0;
    for (let right = pos; right < n; right++) {
        const now = balance[right + 1];
        const less = now - 1;
        const zeros = starts.get(now) || 0;
        const ones = starts.get(less) || 0;
        count += zeros + ones;
    }
    return count;
}
