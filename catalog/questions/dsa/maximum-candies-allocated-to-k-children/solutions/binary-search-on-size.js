function maximumCandies(candies, k) {
    let lo = 0, hi = 0;
    for (const c of candies) {
        if (c > hi) hi = c;
    }
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        let piles = 0;
        for (const c of candies) piles += Math.floor(c / mid);
        if (piles >= k) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
