def grid_game(grid: list[list[int]]) -> int:
    n = len(grid[0])
    best = None
    for j in range(n):
        top = [0 if c <= j else grid[0][c] for c in range(n)]
        bottom = [0 if c >= j else grid[1][c] for c in range(n)]
        # One sweep finds the second robot's best turning column for this first path.
        prefix = 0
        suffix = sum(bottom)
        second = 0
        for k in range(n):
            prefix += top[k]
            total = prefix + suffix
            second = max(second, total)
            suffix -= bottom[k]
        if best is None or second < best:
            best = second
    return best
