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
    const timesOnTrip = values.map(() => 0);
    timesOnTrip[0] = 1;
    let best = values[0];
    const explore = (node, spent, quality) => {
        if (node === 0) best = Math.max(best, quality);
        const secondsLeft = maxTime - spent;
        for (const [next, time] of roads[node]) {
            if (time > secondsLeft) continue;
            const gain = timesOnTrip[next] === 0 ? values[next] : 0;
            timesOnTrip[next]++;
            explore(next, spent + time, quality + gain);
            timesOnTrip[next]--;
        }
    };
    explore(0, 0, values[0]);
    return best;
}
