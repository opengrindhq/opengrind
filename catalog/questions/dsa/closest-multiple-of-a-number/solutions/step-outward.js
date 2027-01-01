function closestMultiple(n, m) {
    for (let gap = 0; gap < m; gap++) {
        // The lower number goes first, so it wins a tie.
        const lower = n - gap;
        const lowerOver = lower % m;
        if (lowerOver === 0) return lower;
        const upper = n + gap;
        const upperOver = upper % m;
        if (upperOver === 0) return upper;
    }
    return n; // never reached: a multiple is at most m / 2 away
}
