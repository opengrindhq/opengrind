def candy_crush(board):
    m, n = len(board), len(board[0])
    grid = [row[:] for row in board]
    while True:
        marked = set()
        for i in range(m):
            for j in range(n):
                v = grid[i][j]
                if v == 0:
                    continue
                if j + 2 < n and grid[i][j + 1] == v and grid[i][j + 2] == v:
                    marked.update({(i, j), (i, j + 1), (i, j + 2)})
                if i + 2 < m and grid[i + 1][j] == v and grid[i + 2][j] == v:
                    marked.update({(i, j), (i + 1, j), (i + 2, j)})
        if not marked:
            return grid
        for i, j in marked:
            grid[i][j] = 0
        for j in range(n):
            column = [grid[i][j] for i in range(m) if grid[i][j] != 0]
            column = [0] * (m - len(column)) + column
            for i in range(m):
                grid[i][j] = column[i]
