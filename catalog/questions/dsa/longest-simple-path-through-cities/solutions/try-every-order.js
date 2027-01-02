function longestRoute(cities, routes, start, goal) {
    const hasRoute = Array.from({length: cities}, () => new Array(cities).fill(false));
    for (const [a, b] of routes) hasRoute[a][b] = true;
    let best = 0;
    const orders = [[start]]; // every order of cities to put before the goal; the list grows as we read it
    for (const order of orders) {
        const plan = [...order, goal];
        const last = plan.length - 1;
        let reached = 0; // the position in the plan that its routes get us to
        while (reached < last && hasRoute[plan[reached]][plan[reached + 1]]) reached++;
        const count = reached === last ? plan.length : 0;
        best = Math.max(best, count);
        for (let city = 0; city < cities; city++) {
            if (city !== goal && !order.includes(city)) orders.push([...order, city]);
        }
    }
    return best;
}
