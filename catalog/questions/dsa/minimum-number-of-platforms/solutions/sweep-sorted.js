/**
 * @param {number[]} arrival
 * @param {number[]} departure
 * @return {number}
 */
function minPlatforms(arrival, departure) {
    const arrivals = [...arrival].sort((a, b) => a - b);
    const departures = [...departure].sort((a, b) => a - b);
    const n = arrivals.length;
    let platforms = 0, best = 0, i = 0, j = 0;
    while (i < n) {
        const arrives = arrivals[i], leaves = departures[j];
        // An arrival at the same time as a departure takes a new platform, so arrivals go first.
        if (arrives <= leaves) {
            platforms++;
            best = Math.max(best, platforms);
            i++;
        } else {
            platforms--;
            j++;
        }
    }
    return best;
}
