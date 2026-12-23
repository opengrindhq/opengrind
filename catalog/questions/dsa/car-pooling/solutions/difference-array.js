/**
 * @param {number[][]} trips
 * @param {number} capacity
 * @return {boolean}
 */
function carPooling(trips, capacity) {
    // The road ends at the farthest drop-off.
    let last = 0;
    for (const [, , end] of trips) {
        last = Math.max(last, end);
    }
    // change[km] is how many people board at km minus how many get off at km.
    const change = new Array(last + 1).fill(0);
    for (const [passengers, start, end] of trips) {
        change[start] += passengers;
        change[end] -= passengers;
    }
    let load = 0;
    for (let km = 0; km <= last; km++) {
        load += change[km];
        if (load > capacity) {
            return false;
        }
    }
    return true;
}
