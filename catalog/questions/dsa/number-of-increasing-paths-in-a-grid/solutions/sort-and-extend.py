def count_paths(grid: list[list[int]]) -> int:
    MOD = 10**9 + 7
    m, n = len(grid), len(grid[0])
    # Biggest values first, so every strictly bigger neighbour is finished before its smaller neighbour.
    cells = sorted(((grid[i][j], i, j) for i in range(m) for j in range(n)), reverse=True)
    ways = [[0] * n for _ in range(m)]  # paths that start at each cell
    total = 0
    for v, i, j in cells:
        around = ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1))
        bigger = [(a, b) for a, b in around if 0 <= a < m and 0 <= b < n and grid[a][b] > v]
        # Every increasing path that goes on into a bigger neighbour.
        onward = sum(ways[a][b] for a, b in bigger)
        # The cell alone, plus all of those.
        ways[i][j] = (1 + onward) % MOD
        total = (total + ways[i][j]) % MOD
    return total
