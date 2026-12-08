def grid_game(grid: list[list[int]]) -> int:
    n = len(grid[0])
    # The first robot takes the path with the most points for itself.
    def own(j):
        return sum(grid[0][: j + 1]) + sum(grid[1][j:])
    j = max(range(n), key=own)
    top = [0 if c <= j else grid[0][c] for c in range(n)]
    bottom = [0 if c >= j else grid[1][c] for c in range(n)]
    return max(sum(top[: k + 1]) + sum(bottom[k:]) for k in range(n))
