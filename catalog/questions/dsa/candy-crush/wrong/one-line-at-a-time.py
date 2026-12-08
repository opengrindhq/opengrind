def candy_crush(board):
    # Wrong on purpose: only the first line found in a round is cleared before the columns fall.
    m, n = len(board), len(board[0])
    grid = [row[:] for row in board]
    while True:
        first = None
        for i in range(m):
            for j in range(n):
                v = grid[i][j]
                if v == 0:
                    continue
                if j + 2 < n and grid[i][j + 1] == v and grid[i][j + 2] == v:
                    first = {(i, j), (i, j + 1), (i, j + 2)}
                    break
                if i + 2 < m and grid[i + 1][j] == v and grid[i + 2][j] == v:
                    first = {(i, j), (i + 1, j), (i + 2, j)}
                    break
            if first:
                break
        if first is None:
            return grid
        for i, j in first:
            grid[i][j] = 0
        for j in range(n):
            column = [grid[i][j] for i in range(m) if grid[i][j] != 0]
            column = [0] * (m - len(column)) + column
            for i in range(m):
                grid[i][j] = column[i]
