function minPatches(nums, n) {
    // Every value below `missing` can already be made.
    let missing = 1, i = 0, patches = 0;
    while (missing <= n) {
        if (i < nums.length && nums[i] <= missing) {
            const x = nums[i];
            missing += x;
            i++;
        } else {
            missing += missing;
            patches++;
        }
    }
    return patches;
}
