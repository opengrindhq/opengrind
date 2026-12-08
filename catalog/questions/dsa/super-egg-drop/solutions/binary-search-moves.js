function superEggDrop(k, n) {
    // Floors settled with this many drops: the sum of C(moves, i) for i from 1 to k.
    const covers = (moves) => {
        let total = 0, term = 1;
        for (let i = 1; i <= Math.min(k, moves); i++) {
            term = term * (moves - i + 1) / i;
            total += term;
            if (total >= n) return true;
        }
        return false;
    };
    let lo = 1, hi = n;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (covers(mid)) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
