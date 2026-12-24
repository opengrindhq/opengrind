/**
 * @param {number[][]} routes
 * @param {number} source
 * @param {number} target
 * @return {number}
 */
function numBusesToDestination(routes, source, target) {
    if (source === target) return 0;
    const seen = new Set([source]);
    let reached = new Set([source]);
    const ridden = new Array(routes.length).fill(false);
    let rides = 0;
    while (reached.size > 0) {
        rides++;
        const frontier = reached;  // board from the last round's new stops
        reached = new Set();
        for (let b = 0; b < routes.length; b++) {
            if (ridden[b] || !routes[b].some((stop) => frontier.has(stop))) continue;
            ridden[b] = true;
            for (const stop of routes[b]) {
                if (stop === target) return rides;
                if (!seen.has(stop)) {
                    seen.add(stop);
                    reached.add(stop);
                }
            }
        }
    }
    return -1;
}
