function countSubarrays(nums, k) {
    const n = nums.length;
    const pos = nums.indexOf(k);
    // Each value above k counts +1, each below k counts -1, and k itself counts 0.
    // k is the median of a subarray exactly when the signs in it add up to 0 or 1.
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        prefix[i + 1] = prefix[i] + (nums[i] > k ? 1 : 0) - (nums[i] < k ? 1 : 0);
    }
    const leftCount = new Map();
    for (let left = 0; left <= pos; left++) {
        leftCount.set(prefix[left], (leftCount.get(prefix[left]) || 0) + 1);
    }
    let total = 0;
    for (let end = pos + 1; end <= n; end++) {
        total += (leftCount.get(prefix[end]) || 0) + (leftCount.get(prefix[end] - 1) || 0);
    }
    return total;
}
