function constructGridLayout(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }

    // Only one size, and the same size turned on its side, has this many touching pairs.
    let cols = 1;
    while (cols < n && (n % cols !== 0 || 2 * n - cols - n / cols !== edges.length)) cols++;
    const rows = Math.floor(n / cols);

    const grid = Array.from({ length: rows }, () => new Array(cols).fill(-1));
    const used = new Array(n).fill(false);
    const options = []; // for each cell reached: the nodes still to try there
    let cell = 0;
    while (0 <= cell && cell < n) {
        const row = Math.floor(cell / cols);
        const col = cell % cols;
        const above = row > 0 ? grid[row - 1][col] : -1;
        const left = col > 0 ? grid[row][col - 1] : -1;
        if (options.length === cell) {
            // First time here: keep the unused nodes joined to both cells already filled beside it.
            const pool = cell === 0 ? adj.map((_, v) => v) : adj[above >= 0 ? above : left];
            options.push(pool.filter((v) => !used[v] && (left < 0 || adj[v].includes(left))));
        } else {
            // Back here: the node in this cell led nowhere, so take it out.
            used[grid[row][col]] = false;
            grid[row][col] = -1;
        }
        if (options[cell].length > 0) {
            const node = options[cell].shift();
            grid[row][col] = node;
            used[node] = true;
            cell++;
        } else {
            options.pop();
            cell--;
        }
    }
    return grid;
}
