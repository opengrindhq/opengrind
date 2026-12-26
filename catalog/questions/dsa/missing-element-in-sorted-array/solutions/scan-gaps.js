function missingElement(nums, k) {
    // k is how many missing numbers are still to go. Each gap that is too small uses up some of them.
    for (let i = 1; i < nums.length; i++) {
        const before = nums[i - 1];
        const gap = nums[i] - before - 1;
        if (k <= gap) {
            const answer = before + k;
            return answer;
        }
        k -= gap;
    }
    // Past the last value every number is missing.
    const answer = nums[nums.length - 1] + k;
    return answer;
}
