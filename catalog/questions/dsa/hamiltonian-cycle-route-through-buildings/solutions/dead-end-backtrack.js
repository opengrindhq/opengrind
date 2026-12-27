function hamiltonianRoute(xs, ys, adjacent) {
    const n = xs.length;
    const full = (1 << n) - 1;
    const dead = new Set();
    const path = [0];
    function extend(node, mask) {
        if (mask === full) return adjacent[node][0] === 1;
        const state = mask * n + node;
        const known = dead.has(state);
        // Unused buildings one road away. A state that already failed has none worth trying.
        const roads = [];
        for (let b = 0; b < n && !known; b++) {
            if (((mask >> b) & 1) === 0 && adjacent[node][b] === 1) roads.push(b);
        }
        for (const nxt of roads) {
            path.push(nxt);
            if (extend(nxt, mask | (1 << nxt))) return true;
            path.pop();
        }
        dead.add(state);
        return false;
    }
    if (!extend(0, 1)) return [[-1]];
    const route = [...path, 0];
    return route.map(i => [xs[i], ys[i]]);
}
