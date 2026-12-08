function maxDistance(position, m) {
    const spots = [...position].sort((a, b) => a - b);
    let lo = 1, hi = spots[spots.length - 1] - spots[0];
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo + 1) / 2);
        let count = 1, last = spots[0];
        for (let i = 1; i < spots.length && count < m; i++) {
            if (spots[i] - last >= mid) {
                count++;
                last = spots[i];
            }
        }
        if (count >= m) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
