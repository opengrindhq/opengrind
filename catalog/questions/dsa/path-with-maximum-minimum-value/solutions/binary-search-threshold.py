from collections import deque


def maximum_minimum_path(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    values = sorted({v for row in grid for v in row})

    def search(score: int) -> set[tuple[int, int]]:
        # The cells reached from the top-left through cells of at least score. It stops at the corner.
        if grid[0][0] < score:
            return set()
        reached = {(0, 0)}
        queue = deque([(0, 0)])
        while queue:
            i, j = queue.popleft()
            if (i, j) == (m - 1, n - 1):
                break
            for x, y in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
                if 0 <= x < m and 0 <= y < n and (x, y) not in reached and grid[x][y] >= score:
                    reached.add((x, y))
                    queue.append((x, y))
        return reached

    lo, hi = 0, len(values) - 1
    while lo < hi:
        mid = (lo + hi + 1) // 2  # rounds up, so lo = mid always moves lo
        score = values[mid]
        reached = search(score)
        if (m - 1, n - 1) in reached:
            lo = mid  # every lower score works too
        else:
            hi = mid - 1  # every higher score fails too
    return values[lo]
