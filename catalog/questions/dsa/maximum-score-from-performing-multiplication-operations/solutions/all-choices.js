function maximumScore(nums, multipliers) {
    // The most that turns t, t + 1, ... can add when nums[lo..hi] is what is left.
    function best(t, lo, hi) {
        if (t === multipliers.length) return 0;
        const frontGain = multipliers[t] * nums[lo];
        const frontRest = best(t + 1, lo + 1, hi);
        const frontTotal = frontGain + frontRest;
        const backGain = multipliers[t] * nums[hi];
        const backRest = best(t + 1, lo, hi - 1);
        const backTotal = backGain + backRest;
        const total = Math.max(frontTotal, backTotal);
        return total;
    }

    return best(0, 0, nums.length - 1);
}
