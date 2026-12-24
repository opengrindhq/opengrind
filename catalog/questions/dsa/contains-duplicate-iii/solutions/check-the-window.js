function containsNearbyAlmostDuplicate(nums, indexDiff, valueDiff) {
    for (let i = 0; i < nums.length; i++) {
        for (let j = Math.max(0, i - indexDiff); j < i; j++) {
            const gap = Math.abs(nums[i] - nums[j]);
            if (gap <= valueDiff) return true;
        }
    }
    return false;
}
