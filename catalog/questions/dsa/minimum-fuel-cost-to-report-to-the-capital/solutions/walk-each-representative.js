function minimumFuelCost(roads, seats) {
    const n = roads.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of roads) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Breadth-first from the capital, to learn each city's parent.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [0];
    seen[0] = true;
    for (let i = 0; i < order.length; i++) {
        const v = order[i];
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                order.push(w);
            }
        }
    }
    // Each representative walks up to the capital, adding one to the count of every road on the way.
    const carried = new Array(n).fill(0);
    for (let city = 1; city < n; city++) {
        let v = city;
        while (v !== 0) {
            carried[v] += 1;
            v = parent[v];
        }
    }
    let fuel = 0;
    // Road v joins city v to its parent.
    for (let v = 1; v < n; v++) {
        const people = carried[v];
        const cars = Math.floor((people + seats - 1) / seats);  // rounded up: a car with a free seat still drives
        fuel += cars;
    }
    return fuel;
}
