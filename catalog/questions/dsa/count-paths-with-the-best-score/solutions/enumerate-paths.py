MOD = 10**9 + 7


def paths_with_max_score(board: list[str]) -> list[int]:
    n = len(board)
    best = [-1, 0]  # the best score so far, and how many routes reach it

    def walk(r, c, score):
        if r == 0 and c == 0:
            if score > best[0]:
                best[0], best[1] = score, 1
            elif score == best[0]:
                best[1] += 1
            return
        for dr, dc in ((-1, 0), (0, -1), (-1, -1)):
            nr, nc = r + dr, c + dc
            if nr >= 0 and nc >= 0 and board[nr][nc] != "X":
                cell = board[nr][nc]
                walk(nr, nc, score + (int(cell) if cell.isdigit() else 0))

    walk(n - 1, n - 1, 0)
    if best[0] < 0:
        return [0, 0]
    return [best[0], best[1] % MOD]
