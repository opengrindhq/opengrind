function missingElement(nums, k) {
    let lo = 0, hi = nums.length;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (nums[mid] - nums[0] - mid >= k) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return nums[0] + k + lo - 1;
}
