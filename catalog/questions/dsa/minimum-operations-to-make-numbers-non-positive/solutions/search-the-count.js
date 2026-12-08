function minOperations(nums, x, y) {
    const enough = (k) => {
        let picks = 0;
        for (const v of nums) {
            const rem = v - k * y;
            if (rem > 0) {
                picks += Math.ceil(rem / (x - y));
                if (picks > k) return false;
            }
        }
        return true;
    };
    let lo = 0, hi = 0;
    for (const v of nums) hi += v;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (enough(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
