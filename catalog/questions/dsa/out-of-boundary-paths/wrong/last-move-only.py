MOD = 10**9 + 7


def find_paths(m, n, max_move, start_row, start_column):
    if max_move == 0:
        return 0
    ways = [[0] * n for _ in range(m)]
    ways[start_row][start_column] = 1
    for _ in range(max_move - 1):
        nxt = [[0] * n for _ in range(m)]
        for r in range(m):
            for c in range(n):
                for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < m and 0 <= nc < n:
                        nxt[nr][nc] = (nxt[nr][nc] + ways[r][c]) % MOD
        ways = nxt
    out = 0
    for r in range(m):
        for c in range(n):
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                if not (0 <= r + dr < m and 0 <= c + dc < n):
                    out = (out + ways[r][c]) % MOD
    return out
