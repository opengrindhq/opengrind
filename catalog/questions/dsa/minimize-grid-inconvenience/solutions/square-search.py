from collections import deque


def minimize_inconvenience(grid: list[list[int]]) -> int:
    n = len(grid)
    dist = [[0 if grid[r][c] == 1 else -1 for c in range(n)] for r in range(n)]
    queue = deque((r, c) for r in range(n) for c in range(n) if grid[r][c] == 1)
    while queue:
        r, c = queue.popleft()
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                nr, nc = r + dr, c + dc
                if 0 <= nr < n and 0 <= nc < n and dist[nr][nc] < 0:
                    dist[nr][nc] = dist[r][c] + 1
                    queue.append((nr, nc))
    base = max(max(row) for row in dist)
    row_max = [max(row) for row in dist]
    col_max = [max(dist[r][c] for r in range(n)) for c in range(n)]
    zeros = [[0] * (n + 1) for _ in range(n + 1)]
    for r in range(n):
        for c in range(n):
            zeros[r + 1][c + 1] = zeros[r][c + 1] + zeros[r + 1][c] - zeros[r][c] + (grid[r][c] == 0)

    def feasible(limit: int) -> bool:
        if limit >= base:
            return True
        far_rows = [r for r in range(n) if row_max[r] > limit]
        far_cols = [c for c in range(n) if col_max[c] > limit]
        lo_r = max(0, far_rows[-1] - limit)
        hi_r = min(n - 1, far_rows[0] + limit)
        lo_c = max(0, far_cols[-1] - limit)
        hi_c = min(n - 1, far_cols[0] + limit)
        if lo_r > hi_r or lo_c > hi_c:
            return False
        count = zeros[hi_r + 1][hi_c + 1] - zeros[lo_r][hi_c + 1] - zeros[hi_r + 1][lo_c] + zeros[lo_r][lo_c]
        return count > 0

    lo, hi = 0, base
    while lo < hi:
        mid = (lo + hi) // 2
        if feasible(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
