function singleNonDuplicate(nums) {
    let lo = 0, hi = nums.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const even = mid % 2 === 0 ? mid : mid - 1;
        // Before the single value a pair starts at every even position; from it on, none does.
        const value = nums[even], after = nums[even + 1];
        if (value === after) {
            lo = even + 2;
        } else {
            hi = even;
        }
    }
    return nums[lo];
}
