/**
 * @param {number[][]} trips
 * @param {number} capacity
 * @return {boolean}
 */
function carPooling(trips, capacity) {
    // change[km] is how many people board at km minus how many get off at km.
    const change = new Array(1002).fill(0);
    for (const [passengers, start, end] of trips) {
        change[start] += passengers;
        change[end] -= passengers;
    }
    let load = 0;
    for (let km = 0; km <= 1000; km++) {
        load += change[km];
        if (load > capacity) {
            return false;
        }
    }
    return true;
}
