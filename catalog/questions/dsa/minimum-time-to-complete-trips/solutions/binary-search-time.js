function minimumTime(time, totalTrips) {
    let fastest = Infinity;
    for (const tripTime of time) fastest = Math.min(fastest, tripTime);
    // The fastest bus alone reaches the target by this time, so the answer is no larger.
    let low = 1;
    let high = fastest * totalTrips;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        // A bus finishes one trip for each whole trip time that fits into mid.
        let trips = 0;
        for (const tripTime of time) trips += Math.floor(mid / tripTime);
        if (trips >= totalTrips) {
            high = mid; // mid is enough, so every later time is too; mid may still be the least
        } else {
            low = mid + 1; // mid is too early, so every earlier time is too
        }
    }
    return low;
}
