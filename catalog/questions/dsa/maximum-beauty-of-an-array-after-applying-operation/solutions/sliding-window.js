function maximumBeauty(nums, k) {
    nums.sort((a, b) => a - b);
    let left = 0;
    let maxBeauty = 0;
    const maxDiff = 2 * k;

    for (let right = 0; right < nums.length; right++) {
        while (nums[right] - nums[left] > maxDiff) {
            left++;
        }
        const windowSize = right - left + 1;
        if (windowSize > maxBeauty) {
            maxBeauty = windowSize;
        }
    }

    return maxBeauty;
}
