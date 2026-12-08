def number_of_paths(grid: list[list[int]], k: int) -> int:
    m, n = len(grid), len(grid[0])
    count = 0
    # Each entry is a cell reached so far and the sum of the route up to and including it.
    stack = [(0, 0, 0)]
    while stack:
        i, j, total = stack.pop()
        total += grid[i][j]
        if i == m - 1 and j == n - 1:
            if total % k == 0:
                count += 1
            continue
        if i + 1 < m:
            stack.append((i + 1, j, total))
        if j + 1 < n:
            stack.append((i, j + 1, total))
    return count % (10**9 + 7)
