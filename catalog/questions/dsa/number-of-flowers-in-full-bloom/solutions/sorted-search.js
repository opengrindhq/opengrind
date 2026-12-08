function fullBloomFlowers(flowers, people) {
    const starts = flowers.map((f) => f[0]).sort((a, b) => a - b);
    const ends = flowers.map((f) => f[1]).sort((a, b) => a - b);

    // How many values in the sorted array are at most t.
    const countAtMost = (sorted, t) => {
        let lo = 0, hi = sorted.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (sorted[mid] <= t) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };

    // How many values in the sorted array are below t.
    const countBelow = (sorted, t) => {
        let lo = 0, hi = sorted.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (sorted[mid] < t) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };

    return people.map((t) => countAtMost(starts, t) - countBelow(ends, t));
}
