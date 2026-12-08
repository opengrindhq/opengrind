function rob(nums) {
    if (nums.length === 1) {
        return nums[0];
    }
    return Math.max(lineMax(nums, 1, nums.length), lineMax(nums, 0, nums.length - 1));
}

function lineMax(nums, from, to) {
    let take = 0;
    let skip = 0;
    for (let i = from; i < to; i++) {
        const nextTake = skip + nums[i];
        skip = Math.max(skip, take);
        take = nextTake;
    }
    return Math.max(take, skip);
}
