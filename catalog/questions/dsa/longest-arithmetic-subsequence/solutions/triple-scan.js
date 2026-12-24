function longestArithSeqLength(nums) {
    const n = nums.length;
    let best = 2;  // any two numbers form a run
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const step = nums[j] - nums[i];
            // Walk forward, taking the first later number that continues the run.
            let last = j;  // position of the last number taken
            let target = nums[last] + step;
            let length = 2;
            for (let k = j + 1; k < n; k++) {
                if (nums[k] === target) {
                    last = k;
                    target = nums[last] + step;
                    length++;
                }
            }
            best = Math.max(best, length);
        }
    }
    return best;
}
