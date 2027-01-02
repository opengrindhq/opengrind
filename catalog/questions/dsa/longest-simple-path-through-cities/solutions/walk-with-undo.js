function longestRoute(cities, routes, start, goal) {
    const graph = Array.from({length: cities}, () => []);
    for (const [a, b] of routes) graph[a].push(b);
    const onPath = new Array(cities).fill(false);
    let best = 0;

    function walk(city, count) {
        if (city === goal) {
            best = Math.max(best, count);
            return;
        }
        onPath[city] = true;
        for (const nextCity of graph[city]) {
            if (!onPath[nextCity]) walk(nextCity, count + 1);
        }
        onPath[city] = false;
    }

    walk(start, 1);
    return best;
}
