function findMaxAverage(nums, k) {
    let best = -Infinity;
    for (let start = 0; start + k <= nums.length; start++) {
        let total = 0;  // every number of this block, from scratch
        for (let j = start; j < start + k; j++) total += nums[j];
        if (total > best) best = total;
    }
    return best / k;
}
