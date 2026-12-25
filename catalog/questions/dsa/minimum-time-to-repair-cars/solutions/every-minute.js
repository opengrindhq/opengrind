/**
 * @param {number[]} ranks
 * @param {number} cars
 * @return {number}
 */
function repairCars(ranks, cars) {
    // Try every minute in turn, counting the cars that could be finished by then.
    let minutes = 0;
    while (true) {
        // A rank-r mechanic finishes n cars in r * n * n minutes, so n is at most the root of minutes / r.
        let done = 0;
        for (const rank of ranks) done += Math.floor(Math.sqrt(Math.floor(minutes / rank)));
        if (done >= cars) return minutes;
        minutes++;
    }
}
