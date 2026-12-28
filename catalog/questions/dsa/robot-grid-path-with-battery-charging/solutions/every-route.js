// Compares left to right, so the first number that differs decides.
function compareCost(a, b) {
    for (let i = 0; i < 3; i++) {
        if (a[i] !== b[i]) return a[i] - b[i];
    }
    return 0;
}

// Every way to carry path on to the destination without entering a cell twice.
function allRoutes(grid, path) {
    const [r, c] = path[path.length - 1];
    if (grid[r][c] === 'T') return [path];
    const routes = [];
    for (const [nr, nc] of [[r, c + 1], [r + 1, c], [r, c - 1], [r - 1, c]]) {
        if (nr < 0 || nr >= grid.length || nc < 0 || nc >= grid[0].length) continue;
        if (path.some(([pr, pc]) => pr === nr && pc === nc)) continue;
        routes.push(...allRoutes(grid, [...path, [nr, nc]]));
    }
    return routes;
}

function minCostRoute(grid) {
    const sr = grid.findIndex((row) => row.includes('S'));
    const sc = grid[sr].indexOf('S');
    const routes = allRoutes(grid, [[sr, sc]]);
    let best = null;
    for (const route of routes) {
        const charges = route.filter(([r, c]) => grid[r][c] === 'C').length;
        const moves = route.length - 1;
        const battery = moves - charges; // every move uses one charge or one battery
        const cost = [charges, battery, moves];
        if (best === null || compareCost(cost, best) < 0) best = cost;
    }
    return best;
}
