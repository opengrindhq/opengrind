/**
 * @param {number[][]} trips
 * @param {number} capacity
 * @return {boolean}
 */
function carPooling(trips, capacity) {
    // The road is at most 1000 kilometres, so checking each one is fast enough at the limits.
    for (let km = 0; km <= 1000; km++) {
        let load = 0;
        for (const [passengers, start, end] of trips) {
            if (start <= km && km < end) {
                load += passengers;
            }
        }
        if (load > capacity) {
            return false;
        }
    }
    return true;
}
