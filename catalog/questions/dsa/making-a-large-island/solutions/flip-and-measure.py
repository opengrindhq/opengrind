from collections import deque


def largest_island(grid: list[list[int]]) -> int:
    n = len(grid)
    best = 0
    for si in range(n):
        for sj in range(n):
            if grid[si][sj] == 1:
                continue
            grid[si][sj] = 1  # flip this zero, measure the island it joins, then put the zero back
            seen = {(si, sj)}
            queue = deque([(si, sj)])
            while queue:
                i, j = queue.popleft()
                for ni, nj in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
                    if 0 <= ni < n and 0 <= nj < n and grid[ni][nj] == 1 and (ni, nj) not in seen:
                        seen.add((ni, nj))
                        queue.append((ni, nj))
            best = max(best, len(seen))
            grid[si][sj] = 0
    # With no zero at all, the grid is one island.
    return best if best else n * n
