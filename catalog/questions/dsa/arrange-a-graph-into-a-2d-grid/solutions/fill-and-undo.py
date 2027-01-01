def construct_grid_layout(n, edges):
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    # Only one size, and the same size turned on its side, has this many touching pairs.
    cols = 1
    while cols < n and (n % cols != 0 or 2 * n - cols - n // cols != len(edges)):
        cols += 1
    rows = n // cols

    grid = [[None] * cols for _ in range(rows)]
    used = [False] * n
    options = []                # for each cell reached: the nodes still to try there
    cell = 0
    while 0 <= cell < n:
        row, col = cell // cols, cell % cols
        above = grid[row - 1][col] if row > 0 else None
        left = grid[row][col - 1] if col > 0 else None
        if len(options) == cell:
            # First time here: keep the unused nodes joined to both cells already filled beside it.
            pool = range(n) if cell == 0 else adj[above] if row > 0 else adj[left]
            options.append([v for v in pool if not used[v] and (col == 0 or left in adj[v])])
        else:
            # Back here: the node in this cell led nowhere, so take it out.
            used[grid[row][col]] = False
            grid[row][col] = None
        if options[cell]:
            node = options[cell].pop(0)
            grid[row][col] = node
            used[node] = True
            cell += 1
        else:
            options.pop()
            cell -= 1
    return grid
