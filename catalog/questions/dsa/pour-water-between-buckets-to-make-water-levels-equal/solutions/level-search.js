function maxEqualLevel(buckets, loss) {
    const b = [...buckets].sort((x, y) => x - y);
    const n = b.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + b[i];
    const countBelow = (x) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const m = (lo + hi) >> 1;
            if (b[m] < x) lo = m + 1; else hi = m;
        }
        return lo;
    };
    const countUpTo = (x) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const m = (lo + hi) >> 1;
            if (b[m] <= x) lo = m + 1; else hi = m;
        }
        return lo;
    };
    const keep = (100 - loss) / 100;
    let lo = 0, hi = b[n - 1];
    for (let iter = 0; iter < 100; iter++) {
        const mid = (lo + hi) / 2;
        const below = countBelow(mid);
        const above = countUpTo(mid);
        const higher = n - above;
        const lowWater = prefix[below];
        const highWater = prefix[n] - prefix[above];
        const deficit = below * mid - lowWater;
        const surplus = highWater - higher * mid;
        const arrives = surplus * keep; // the rest leaks on the way
        if (arrives >= deficit) lo = mid; else hi = mid;
    }
    return lo;
}
