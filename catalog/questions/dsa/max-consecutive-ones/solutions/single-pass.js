function findMaxConsecutiveOnes(nums) {
    let best = 0, run = 0;
    for (const value of nums) {
        if (value === 1) {
            run++;
            best = Math.max(best, run);
        } else {
            run = 0;
        }
    }
    return best;
}
