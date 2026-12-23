function sortColors(nums) {
    let low = 0, mid = 0, high = nums.length - 1;
    // Before low: 0s. From low up to mid: 1s. From mid to high: not looked at yet. After high: 2s.
    while (mid <= high) {
        if (nums[mid] === 0) {
            [nums[low], nums[mid]] = [nums[mid], nums[low]];
            low++;
            mid++;
        } else if (nums[mid] === 1) {
            mid++;
        } else {
            [nums[mid], nums[high]] = [nums[high], nums[mid]];
            high--;  // mid stays: the value that came in has not been looked at
        }
    }
}
