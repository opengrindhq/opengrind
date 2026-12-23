function findMaxLength(nums) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        let ones = 0;
        let zeros = 0;
        for (let end = start; end < nums.length; end++) {
            if (nums[end] === 1) {
                ones++;
            } else {
                zeros++;
            }
            if (ones === zeros) {
                const length = end - start + 1;
                best = Math.max(best, length);
            }
        }
    }
    return best;
}
