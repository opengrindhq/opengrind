function lengthOfLongestSubsequence(nums, target) {
    const n = nums.length;
    let best = -1;
    // Each bit of mask says whether the matching position is picked.
    for (let mask = 0; mask < 2 ** n; mask++) {
        let total = 0;
        const picks = [];
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                total += nums[i];
                picks.push(i);
            }
        }
        const count = picks.length;
        if (total === target && count > best) best = count;
    }
    return best;
}
