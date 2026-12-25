function waysToSplitArray(nums) {
    let total = 0;
    for (const x of nums) {
        total += x;
    }
    let left = 0;
    let count = 0;
    // The last position is not a cut: nothing would be left on the right.
    for (let i = 0; i < nums.length - 1; i++) {
        const x = nums[i];  // the one number that crosses to the left part
        left += x;
        const right = total - left;
        if (left >= right) {
            count++;
        }
    }
    return count;
}
