function rob(nums) {
    const n = nums.length;
    if (n === 1) {
        return nums[0];
    }
    let best = 0;
    // The first and last houses touch, so every allowed choice leaves out one of them.
    // Run the straight row twice: on houses 1..n-1 (first left out), then on 0..n-2 (last left out).
    for (const [start, end] of [[1, n], [0, n - 1]]) {
        // take: the best total of this run if house i is taken; skip: if it is not.
        let take = 0;
        let skip = 0;
        for (let i = start; i < end; i++) {
            const money = nums[i];
            const nextTake = skip + money;
            skip = Math.max(skip, take);
            take = nextTake;
        }
        best = Math.max(best, take, skip);
    }
    return best;
}
