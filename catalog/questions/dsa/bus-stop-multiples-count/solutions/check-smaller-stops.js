function countBuses(stops) {
    const starts = [];
    for (let stop = 1; stop <= stops.length; stop++) {
        const here = stops[stop - 1];
        let taken = 0; // buses here that started at a smaller stop
        for (let earlier = 1; earlier < stop; earlier++) {
            if (stop % earlier === 0) taken += starts[earlier - 1];
        }
        starts.push(here - taken);
    }
    return starts;
}
