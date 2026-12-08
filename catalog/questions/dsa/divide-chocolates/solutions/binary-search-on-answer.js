function divideChocolates(arr, k) {
    const enough = (target) => {
        let pieces = 0, run = 0;
        for (const x of arr) {
            run += x;
            if (run >= target) {
                pieces++;
                run = 0;
            }
        }
        return pieces >= k + 1;
    };
    let lo = arr[0], hi = 0;
    for (const x of arr) {
        lo = Math.min(lo, x);
        hi += x;
    }
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo + 1) / 2);
        if (enough(mid)) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
