function findMin(nums) {
    let lo = 0, hi = nums.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (nums[mid] < nums[hi]) {
            hi = mid;
        } else if (nums[mid] > nums[hi]) {
            lo = mid + 1;
        } else {
            hi--;
        }
    }
    return nums[lo];
}
