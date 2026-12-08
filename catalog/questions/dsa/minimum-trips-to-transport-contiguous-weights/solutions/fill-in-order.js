function minTrips(weights, k) {
    let trips = 1;
    let load = 0;
    for (const w of weights) {
        if (load + w > k) {
            trips++;
            load = w;
        } else {
            load += w;
        }
    }
    return trips;
}
