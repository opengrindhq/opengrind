function countNonDecreasingSubarrays(nums, k) {
    const n = nums.length;
    let total = 0;
    for (let left = 0; left < n; left++) {
        let highest = nums[left];
        let cost = 0;
        for (let right = left; right < n; right++) {
            if (nums[right] > highest) highest = nums[right];
            const lift = highest - nums[right]; // nums[right] must reach the highest value so far
            cost += lift;
            if (cost > k) break; // a longer subarray costs at least as much
            total++;
        }
    }
    return total;
}
