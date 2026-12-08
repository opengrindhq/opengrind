function minimumTime(time, totalTrips) {
    let fastest = Infinity;
    for (const t of time) fastest = Math.min(fastest, t);
    let lo = 1;
    let hi = fastest * totalTrips;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        let trips = 0;
        for (const t of time) trips += Math.floor(mid / t);
        if (trips >= totalTrips) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
