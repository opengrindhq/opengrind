function upperBound(nums, x) {
    let low = 0, high = nums.length;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const value = nums[mid];
        if (value > x) high = mid; // mid may be the answer, nothing after it can be
        else low = mid + 1; // neither mid nor anything before it is greater
    }
    return low;
}
