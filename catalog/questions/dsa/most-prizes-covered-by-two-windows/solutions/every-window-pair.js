function maximizeWin(prizePositions, k) {
    const xs = prizePositions;  // sorted

    // First index whose position is at least the limit.
    const firstAtLeast = (limit) => {
        let lo = 0, hi = xs.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (xs[mid] < limit) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    // Prizes at positions lo through hi. None when lo is past hi.
    const count = (lo, hi) => (lo <= hi ? firstAtLeast(hi + 1) - firstAtLeast(lo) : 0);

    const starts = [...new Set(xs)];
    let best = 0;
    for (const a of starts) {
        for (const b of starts) {
            const first = count(a, a + k);
            const second = count(b, b + k);
            // The windows share the positions from the later start to the earlier end.
            const shared = count(Math.max(a, b), Math.min(a, b) + k);
            const total = first + second - shared;
            best = Math.max(best, total);
        }
    }
    return best;
}
