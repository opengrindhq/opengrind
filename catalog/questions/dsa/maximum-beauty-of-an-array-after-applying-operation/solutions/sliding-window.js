function maximumBeauty(nums, k) {
    nums.sort((a, b) => a - b);
    let left = 0;
    let best = 0;
    const span = 2 * k;

    for (let right = 0; right < nums.length; right++) {
        while (nums[right] - nums[left] > span) {
            left++;
        }
        const size = right - left + 1;
        if (size > best) {
            best = size;
        }
    }

    return best;
}
