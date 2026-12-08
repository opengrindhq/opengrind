MOD = 10**9 + 7


def find_paths(m, n, max_move, start_row, start_column):
    ways = [[0] * n for _ in range(m)]
    ways[start_row][start_column] = 1
    out = 0
    for _ in range(max_move - 1):
        nxt = [[0] * n for _ in range(m)]
        for r in range(m):
            for c in range(n):
                w = ways[r][c]
                if w == 0:
                    continue
                for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < m and 0 <= nc < n:
                        nxt[nr][nc] = (nxt[nr][nc] + w) % MOD
                    else:
                        out = (out + w) % MOD
        ways = nxt
    return out
