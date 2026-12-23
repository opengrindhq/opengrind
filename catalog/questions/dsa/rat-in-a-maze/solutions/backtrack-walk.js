/**
 * @param {number[][]} grid
 * @return {string[]}
 */
function findPaths(grid) {
    const n = grid.length;
    const moves = [[1, 0, "D"], [0, -1, "L"], [0, 1, "R"], [-1, 0, "U"]];
    const seen = Array.from({ length: n }, () => new Array(n).fill(false));
    const routes = [];
    const route = [];

    function walk(r, c) {
        if (r === n - 1 && c === n - 1) {
            routes.push(route.join(""));
            return;
        }
        for (const [dr, dc, name] of moves) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= n || nc < 0 || nc >= n) continue;
            if (grid[nr][nc] !== 1 || seen[nr][nc]) continue;
            seen[nr][nc] = true;
            route.push(name);
            walk(nr, nc);
            seen[nr][nc] = false; // free the cell, so another route can use it
            route.pop();
        }
    }

    if (grid[0][0] === 1) {
        seen[0][0] = true;
        walk(0, 0);
    }
    return routes;
}
