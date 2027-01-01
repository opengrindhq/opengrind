function countSubarrays(nums, k) {
    const n = nums.length;
    let count = 0;
    for (let left = 0; left < n; left++) {
        for (let right = left; right < n; right++) {
            const ordered = nums.slice(left, right + 1).sort((a, b) => a - b);
            const size = right - left + 1;
            // The middle place. For an even size this is the left of the two middle places.
            const middle = Math.floor((size - 1) / 2);
            const median = ordered[middle];
            if (median === k) {
                count++;
            }
        }
    }
    return count;
}
