/**
 * @param {number[][]} routes
 * @param {number} source
 * @param {number} target
 * @return {number}
 */
function numBusesToDestination(routes, source, target) {
    if (source === target) return 0;
    const busesAt = new Map();
    routes.forEach((stops, b) => {
        for (const stop of stops) {
            if (!busesAt.has(stop)) busesAt.set(stop, []);
            busesAt.get(stop).push(b);
        }
    });
    const rides = new Array(routes.length).fill(0);  // 0 means not boarded yet
    const seen = new Set([source]);
    const queue = [];
    let head = 0;
    for (const b of busesAt.get(source) || []) {
        rides[b] = 1;
        queue.push(b);
    }
    while (head < queue.length) {
        const b = queue[head++];
        for (const stop of routes[b]) {
            if (stop === target) return rides[b];
            if (seen.has(stop)) continue;
            seen.add(stop);
            for (const nb of busesAt.get(stop) || []) {
                if (rides[nb] === 0) {
                    rides[nb] = rides[b] + 1;
                    queue.push(nb);
                }
            }
        }
    }
    return -1;
}
