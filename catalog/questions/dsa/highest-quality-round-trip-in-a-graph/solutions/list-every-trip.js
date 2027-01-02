/**
 * @param {number[]} values
 * @param {number[][]} edges
 * @param {number} maxTime
 * @return {number}
 */
function bestRoundTrip(values, edges, maxTime) {
    const roads = values.map(() => []);
    for (const [u, v, time] of edges) {
        roads[u].push([v, time]);
        roads[v].push([u, time]);
    }
    let best = 0;
    // Every trip found so far, written out node by node, with its seconds. Longer trips join the end as we read.
    const trips = [[[0], 0]];
    for (const [trip, spent] of trips) {
        const node = trip[trip.length - 1];
        let quality = 0;
        if (node === 0) {
            const nodes = new Set(trip);
            for (const visited of nodes) quality += values[visited];
            best = Math.max(best, quality);
        }
        for (const [next, time] of roads[node]) {
            if (spent + time <= maxTime) trips.push([[...trip, next], spent + time]);
        }
    }
    return best;
}
