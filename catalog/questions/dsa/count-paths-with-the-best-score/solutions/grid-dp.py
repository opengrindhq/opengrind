MOD = 10**9 + 7


def paths_with_max_score(board: list[str]) -> list[int]:
    n = len(board)
    # One spare row and column of -1 and 0, so a cell on the edge needs no special case.
    best = [[-1] * (n + 1) for _ in range(n + 1)]  # best score from S to each cell, -1 if none
    ways = [[0] * (n + 1) for _ in range(n + 1)]  # routes that reach that best score
    best[n - 1][n - 1] = 0
    ways[n - 1][n - 1] = 1
    for r in range(n - 1, -1, -1):
        for c in range(n - 1, -1, -1):
            cell = board[r][c]
            if cell == "X" or (r == n - 1 and c == n - 1):
                continue
            below, right, diagonal = best[r + 1][c], best[r][c + 1], best[r + 1][c + 1]
            top = max(below, right, diagonal)
            if top < 0:
                continue
            value = int(cell) if cell.isdigit() else 0
            from_below = ways[r + 1][c] if below == top else 0
            from_right = ways[r][c + 1] if right == top else 0
            from_diagonal = ways[r + 1][c + 1] if diagonal == top else 0
            best[r][c] = top + value
            ways[r][c] = (from_below + from_right + from_diagonal) % MOD
    if best[0][0] < 0:
        return [0, 0]
    return [best[0][0], ways[0][0]]
