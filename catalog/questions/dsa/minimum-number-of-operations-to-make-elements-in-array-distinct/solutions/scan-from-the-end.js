function minimumOperations(nums) {
    const seen = new Set();
    let start = nums.length;
    for (let i = nums.length - 1; i >= 0; i--) {
        if (seen.has(nums[i])) break;
        seen.add(nums[i]);
        start = i;
    }
    // Every step removes three elements, so round the count of elements to remove up to whole steps.
    return Math.floor((start + 2) / 3);
}
