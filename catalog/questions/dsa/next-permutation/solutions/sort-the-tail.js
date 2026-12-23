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
    const sorted = nums.slice(tail).sort((a, b) => a - b);
    for (let k = 0; k < sorted.length; k++) {
        nums[tail + k] = sorted[k];
    }
}
