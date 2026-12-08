def split_best(br, tl):
    n = len(br)
    top = [0] * (n + 1)
    for r in range(1, n + 1):
        top[r] = max(top[r - 1], max(br[r - 1]))
    bottom = [0] * (n + 1)
    for r in range(n - 1, -1, -1):
        bottom[r] = max(bottom[r + 1], max(tl[r]))
    return max((min(top[r], bottom[r]) for r in range(1, n)), default=0)


def transpose(grid):
    return [list(row) for row in zip(*grid)]


def largest_square_pair(grid: list[list[bool]]) -> int:
    n, m = len(grid), len(grid[0])
    br = [[0] * m for _ in range(n)]
    for i in range(n):
        for j in range(m):
            if grid[i][j]:
                up = br[i - 1][j] if i > 0 else 0
                left = br[i][j - 1] if j > 0 else 0
                diag = br[i - 1][j - 1] if i > 0 and j > 0 else 0
                br[i][j] = min(up, left, diag) + 1
    tl = [[0] * m for _ in range(n)]
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            if grid[i][j]:
                down = tl[i + 1][j] if i + 1 < n else 0
                right = tl[i][j + 1] if j + 1 < m else 0
                diag = tl[i + 1][j + 1] if i + 1 < n and j + 1 < m else 0
                tl[i][j] = min(down, right, diag) + 1
    return max(split_best(br, tl), split_best(transpose(br), transpose(tl)))
