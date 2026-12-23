function findMaxConsecutiveOnes(nums) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        let end = start;
        while (end < nums.length && nums[end] === 1) {
            end++;
        }
        const length = end - start;
        best = Math.max(best, length);
    }
    return best;
}
