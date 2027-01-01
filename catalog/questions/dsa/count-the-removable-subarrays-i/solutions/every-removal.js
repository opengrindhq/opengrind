function incremovableSubarrayCount(nums) {
    const n = nums.length;
    let count = 0;
    // Take out nums[l..r] for every l and r, join the rest, and check that it rises all the way.
    for (let l = 0; l < n; l++) {
        let found = 0;
        for (let r = l; r < n; r++) {
            const rest = nums.slice(0, l).concat(nums.slice(r + 1));
            let rises = true;
            for (let i = 1; i < rest.length; i++) {
                if (rest[i - 1] >= rest[i]) {
                    rises = false;
                    break;
                }
            }
            if (rises) found++;
        }
        count += found;
    }
    return count;
}
