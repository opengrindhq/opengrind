def lex_smallest_path(grid: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: skip a cell only when both of its own moves are blocked. Dead ends further in are missed.
    n = len(grid)
    m = len(grid[0])

    def is_open(r: int, c: int) -> bool:
        return r < n and c < m and grid[r][c] == 0

    def usable(r: int, c: int) -> bool:
        if not is_open(r, c):
            return False
        return (r, c) == (n - 1, m - 1) or is_open(r, c + 1) or is_open(r + 1, c)

    r, c = 0, 0
    path = [[0, 0]]
    while (r, c) != (n - 1, m - 1):
        if usable(r, c + 1):
            c += 1
        elif usable(r + 1, c):
            r += 1
        else:
            return [[-1, -1]]
        path.append([r, c])
    return path
