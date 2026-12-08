from collections import deque


def min_climbing_ability(grid: list[list[str]], start_row: int, start_col: int, end_row: int, end_col: int) -> int:
    # Wrong on purpose: a jump covers at most k - 1 cells, so a jump of exactly k is never allowed.
    rows = len(grid)
    cols = len(grid[0])

    def reachable(k: int) -> bool:
        seen = [[False] * cols for _ in range(rows)]
        seen[start_row][start_col] = True
        queue = deque([(start_row, start_col)])
        while queue:
            r, c = queue.popleft()
            if r == end_row and c == end_col:
                return True
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and grid[nr][nc] == '.':
                    seen[nr][nc] = True
                    queue.append((nr, nc))
            for d in range(1, min(k, r)):
                nr = r - d
                if not seen[nr][c] and grid[nr][c] == '.':
                    seen[nr][c] = True
                    queue.append((nr, c))
        return False

    if not reachable(rows - 1):
        return -1
    lo, hi = 0, rows - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if reachable(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
