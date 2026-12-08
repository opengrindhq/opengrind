from collections import deque


def maximum_minimum_path(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    values = sorted({v for row in grid for v in row})

    def reachable(threshold: int) -> bool:
        if grid[0][0] < threshold:
            return False
        seen = [[False] * n for _ in range(m)]
        seen[0][0] = True
        queue = deque([(0, 0)])
        while queue:
            i, j = queue.popleft()
            if (i, j) == (m - 1, n - 1):
                return True
            for x, y in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
                if 0 <= x < m and 0 <= y < n and not seen[x][y] and grid[x][y] >= threshold:
                    seen[x][y] = True
                    queue.append((x, y))
        return False

    lo, hi = 0, len(values) - 1
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if reachable(values[mid]):
            lo = mid
        else:
            hi = mid - 1
    return values[lo]
