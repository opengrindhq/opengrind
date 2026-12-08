from collections import deque


def minimum_effort_path(heights: list[list[int]]) -> int:
    # Wrong on purpose: a step must be strictly smaller than the limit to count.
    rows, cols = len(heights), len(heights[0])

    def reachable(limit: int) -> bool:
        seen = [[False] * cols for _ in range(rows)]
        seen[0][0] = True
        queue = deque([(0, 0)])
        while queue:
            r, c = queue.popleft()
            if (r, c) == (rows - 1, cols - 1):
                return True
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc]:
                    if abs(heights[nr][nc] - heights[r][c]) < limit:
                        seen[nr][nc] = True
                        queue.append((nr, nc))
        return False

    lo = 0
    hi = max(max(row) for row in heights) - min(min(row) for row in heights)
    while lo < hi:
        mid = (lo + hi) // 2
        if reachable(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
