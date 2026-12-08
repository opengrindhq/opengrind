function hamiltonianRoute(xs, ys, adjacent) {
    const n = xs.length;
    const full = (1 << n) - 1;
    const dead = new Set();
    const path = [0];
    function extend(node, mask) {
        if (mask === full) return adjacent[node][0] === 1;
        const key = mask * n + node;
        if (dead.has(key)) return false;
        for (let nxt = 0; nxt < n; nxt++) {
            if (((mask >> nxt) & 1) === 0 && adjacent[node][nxt] === 1) {
                path.push(nxt);
                if (extend(nxt, mask | (1 << nxt))) return true;
                path.pop();
            }
        }
        dead.add(key);
        return false;
    }
    if (!extend(0, 1)) return [[-1]];
    const route = path.map(i => [xs[i], ys[i]]);
    route.push([xs[0], ys[0]]);
    return route;
}
