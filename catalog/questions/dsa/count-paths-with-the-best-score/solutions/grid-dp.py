MOD = 10**9 + 7


def paths_with_max_score(board: list[str]) -> list[int]:
    n = len(board)
    best = [[-1] * n for _ in range(n)]  # best score of a route from S to each cell, -1 if none
    ways = [[0] * n for _ in range(n)]  # routes that reach that best score
    best[n - 1][n - 1] = 0
    ways[n - 1][n - 1] = 1
    for r in range(n - 1, -1, -1):
        for c in range(n - 1, -1, -1):
            if (r, c) == (n - 1, n - 1) or board[r][c] == "X":
                continue
            top, count = -1, 0
            for pr, pc in ((r + 1, c), (r, c + 1), (r + 1, c + 1)):
                if pr < n and pc < n and best[pr][pc] >= 0:
                    if best[pr][pc] > top:
                        top, count = best[pr][pc], ways[pr][pc]
                    elif best[pr][pc] == top:
                        count = (count + ways[pr][pc]) % MOD
            if top >= 0:
                cell = board[r][c]
                best[r][c] = top + (int(cell) if cell.isdigit() else 0)
                ways[r][c] = count
    if best[0][0] < 0:
        return [0, 0]
    return [best[0][0], ways[0][0]]
