def magic_square(n):
    total = n * (n * n + 1) // 2
    grid = [[0] * n for _ in range(n)]
    used = [False] * (n * n + 1)
    rows_tried = 0

    def fits(r, c):
        if c == n - 1 and sum(grid[r]) != total:
            return False
        if r == n - 1:
            if sum(grid[i][c] for i in range(n)) != total:
                return False
            if c == 0 and sum(grid[i][n - 1 - i] for i in range(n)) != total:
                return False
            if c == n - 1 and sum(grid[i][i] for i in range(n)) != total:
                return False
        return True

    def place(cell):
        nonlocal rows_tried
        if cell == n * n:
            return True
        r, c = cell // n, cell % n
        for value in range(1, n * n + 1):
            if used[value]:
                continue
            grid[r][c], used[value] = value, True
            if fits(r, c):
                solved = place(cell + 1)
                if cell == n - 1:
                    rows_tried += 1
                if solved:
                    return True
            grid[r][c], used[value] = 0, False
        return False

    return grid if place(0) else []
