def number_of_paths(grid: list[list[int]], k: int) -> int:
    m, n = len(grid), len(grid[0])
    count = 0
    route = []  # the cells of the route being walked, only for the pictures
    # Each entry is a cell to walk next and the sum of the route up to, but not including, it.
    stack = [(0, 0, 0)]
    while stack:
        i, j, total = stack.pop()
        total += grid[i][j]
        del route[i + j:]  # step back to where this route branched off
        route.append((i, j))
        if i == m - 1 and j == n - 1:
            left_over = total % k
            if left_over == 0:
                count += 1
            continue
        if i + 1 < m:
            stack.append((i + 1, j, total))
        if j + 1 < n:
            stack.append((i, j + 1, total))
    return count % (10**9 + 7)
