function sortRotated(nums) {
    let start = 0;
    for (let i = 1; i < nums.length; i++) {
        if (nums[i] < nums[i - 1]) {
            start = i;
            break;
        }
    }
    return nums.slice(start).concat(nums.slice(0, start));
}
