def largest_island(grid: list[list[int]]) -> int:
    n = len(grid)
    best = 0
    for si in range(n):
        for sj in range(n):
            if grid[si][sj] == 1:
                continue
            grid[si][sj] = 1  # flip this zero, measure the island it joins, then put the zero back
            seen = {(si, sj)}
            queue = [(si, sj)]
            for i, j in queue:  # the queue grows as the walk finds new cells
                for ni, nj in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
                    if 0 <= ni < n and 0 <= nj < n and grid[ni][nj] == 1 and (ni, nj) not in seen:
                        seen.add((ni, nj))
                        queue.append((ni, nj))
            size = len(seen)
            best = max(best, size)
            grid[si][sj] = 0
    # With no zero at all, the grid is one island.
    return best if best else n * n
