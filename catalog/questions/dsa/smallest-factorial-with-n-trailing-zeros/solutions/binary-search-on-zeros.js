function smallestFactorial(n) {
    let lo = 1, hi = 5 * n + 5;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        let zeros = 0;
        for (let p = 5; p <= mid; p *= 5) zeros += Math.floor(mid / p);
        if (zeros >= n) hi = mid; else lo = mid + 1;
    }
    return lo;
}
