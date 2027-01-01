function earliestArrival(n, channels, source, dest) {
    const inf = Infinity;
    const arrive = new Array(n).fill(inf);
    arrive[source] = 0;
    let changed = true;
    while (changed) {
        changed = false;
        for (const [a, b, t] of channels) {
            for (const [u, v] of [[a, b], [b, a]]) {
                if (arrive[u] === inf) continue;
                const when = Math.max(arrive[u], t);
                if (when < arrive[v]) {
                    arrive[v] = when;
                    changed = true;
                }
            }
        }
    }
    return arrive[dest] < inf ? arrive[dest] : -1;
}
