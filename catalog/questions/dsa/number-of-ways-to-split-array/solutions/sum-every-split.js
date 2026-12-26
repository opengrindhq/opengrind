function waysToSplitArray(nums) {
    const n = nums.length;
    let count = 0;
    // The last position is not a cut: nothing would be left on the right.
    for (let i = 0; i < n - 1; i++) {
        let left = 0;
        for (let j = 0; j <= i; j++) {
            left += nums[j];
        }
        let right = 0;
        for (let j = i + 1; j < n; j++) {
            right += nums[j];
        }
        if (left >= right) {
            count++;
        }
    }
    return count;
}
