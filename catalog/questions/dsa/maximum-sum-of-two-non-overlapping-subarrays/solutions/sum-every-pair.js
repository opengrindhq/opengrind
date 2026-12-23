function maxSumTwoNoOverlap(nums, firstLen, secondLen) {
    const n = nums.length;
    let best = -1;
    // Every start of the first run against every start of the second run, summed directly.
    for (let a = 0; a <= n - firstLen; a++) {
        for (let b = 0; b <= n - secondLen; b++) {
            if (a + firstLen <= b || b + secondLen <= a) {
                let total = 0;
                for (let i = a; i < a + firstLen; i++) total += nums[i];
                for (let i = b; i < b + secondLen; i++) total += nums[i];
                best = Math.max(best, total);
            }
        }
    }
    return best;
}
