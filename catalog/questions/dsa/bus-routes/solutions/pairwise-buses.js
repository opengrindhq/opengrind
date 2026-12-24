/**
 * @param {number[][]} routes
 * @param {number} source
 * @param {number} target
 * @return {number}
 */
function numBusesToDestination(routes, source, target) {
    if (source === target) return 0;
    const stops = routes.map((r) => new Set(r));
    const rides = new Array(routes.length).fill(0);  // 0 means not boarded yet
    const queue = [];
    let head = 0;
    stops.forEach((served, i) => {
        if (served.has(source)) {
            rides[i] = 1;
            queue.push(i);
        }
    });
    while (head < queue.length) {
        const b = queue[head++];
        if (stops[b].has(target)) return rides[b];
        for (let other = 0; other < stops.length; other++) {
            if (rides[other] === 0 && shareStop(stops[b], stops[other])) {
                rides[other] = rides[b] + 1;
                queue.push(other);
            }
        }
    }
    return -1;
}

function shareStop(one, two) {
    if (one.size > two.size) return shareStop(two, one);
    for (const stop of one) {
        if (two.has(stop)) return true;
    }
    return false;
}
