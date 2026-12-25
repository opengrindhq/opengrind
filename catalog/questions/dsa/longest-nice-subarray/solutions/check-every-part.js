function isNice(nums, start, end) {
    for (let a = start; a <= end; a++)
        for (let b = a + 1; b <= end; b++)
            if ((nums[a] & nums[b]) !== 0) return false;
    return true;
}

function longestNiceSubarray(nums) {
    let best = 0;
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            const nice = isNice(nums, start, end);
            if (nice) {
                const length = end - start + 1;
                best = Math.max(best, length);
            }
        }
    }
    return best;
}
