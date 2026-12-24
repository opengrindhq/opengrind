function minimumTime(time, totalTrips) {
    // Try every minute in turn, counting the trips finished by then.
    let minute = 0;
    while (true) {
        minute++;
        let trips = 0;
        for (const tripTime of time) trips += Math.floor(minute / tripTime);
        if (trips >= totalTrips) return minute;
    }
}
