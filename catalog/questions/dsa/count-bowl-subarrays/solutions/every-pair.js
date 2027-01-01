function countBowlSubarrays(nums) {
    const n = nums.length;
    let count = 0;
    for (let left = 0; left < n - 2; left++) {
        let inside = nums[left + 1]; // the tallest wall strictly between the two ends
        for (let right = left + 2; right < n; right++) {
            inside = Math.max(inside, nums[right - 1]);
            if (inside < nums[left] && inside < nums[right]) count++;
        }
    }
    return count;
}
