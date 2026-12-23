function nextPermutation(nums) {
    const last = nums.length - 1;
    let tail = last;  // everything from tail on never rises: its largest order
    let i = tail - 1;
    while (i >= 0 && nums[i] >= nums[tail]) {
        tail = i;
        i--;
    }
    if (i >= 0) {
        let j = last;
        while (nums[j] <= nums[i]) {
            j--;
        }
        [nums[i], nums[j]] = [nums[j], nums[i]];
    }
    let lo = tail, hi = last;
    while (lo < hi) {
        [nums[lo], nums[hi]] = [nums[hi], nums[lo]];
        lo++;
        hi--;
    }
}
