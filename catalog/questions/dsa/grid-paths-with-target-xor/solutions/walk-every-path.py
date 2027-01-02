def count_paths_with_xor_value(grid: list[list[int]], k: int) -> int:
    m, n = len(grid), len(grid[0])
    count = 0
    path = []  # the cells of the path being walked, only for the pictures
    # Each entry is a cell to walk next and the XOR of the path up to, but not including, it.
    stack = [(0, 0, 0)]
    while stack:
        i, j, before = stack.pop()
        so_far = before ^ grid[i][j]
        del path[i + j:]  # step back to where this path branched off
        path.append((i, j))
        if i == m - 1 and j == n - 1:
            numbers = [grid[r][c] for r, c in path]  # only for the pictures
            value = so_far
            if value == k:
                count += 1
            continue
        if i + 1 < m:
            stack.append((i + 1, j, so_far))
        if j + 1 < n:
            stack.append((i, j + 1, so_far))
    return count % (10**9 + 7)
