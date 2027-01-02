function minMismatches(codes, roads, target) {
    const n = codes.length;
    const k = Math.floor(target.length / 3);
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of roads) {
        adj[a].push(b);
        adj[b].push(a);
    }
    let best = target.length; // no walk can get more letters wrong than this
    const cost = (city, start) => {
        let c = 0;
        for (let i = 0; i < 3; i++) if (codes[city][i] !== target[start + i]) c++;
        return c;
    };
    const everyCity = codes.map((_, city) => city);
    const walk = new Array(k).fill(0); // the city at each block
    const count = new Array(k).fill(0); // the mismatches so far, after each block
    const extend = (t) => {
        if (t === k) {
            const total = count[k - 1];
            best = Math.min(best, total);
            return;
        }
        const options = t > 0 ? adj[walk[t - 1]] : everyCity;
        const before = t > 0 ? count[t - 1] : 0;
        for (const city of options) {
            walk[t] = city;
            count[t] = before + cost(city, 3 * t);
            extend(t + 1);
        }
    };
    extend(0);
    return best;
}
