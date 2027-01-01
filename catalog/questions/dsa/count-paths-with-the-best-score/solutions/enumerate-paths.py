MOD = 10**9 + 7
MOVES = (("up", -1, 0), ("left", 0, -1), ("diagonal", -1, -1))


def paths_with_max_score(board: list[str]) -> list[int]:
    n = len(board)
    best = -1  # the best score so far, -1 if no route has reached E
    ways = 0  # how many routes reach it

    def walk(r, c, score):
        nonlocal best, ways
        if r == 0 and c == 0:
            total = score  # a finished route
            if total > best:
                best, ways = total, 1
            elif total == best:
                ways += 1
            return
        for move, dr, dc in MOVES:
            nr, nc = r + dr, c + dc
            if nr >= 0 and nc >= 0 and board[nr][nc] != "X":
                cell = board[nr][nc]
                walk(nr, nc, score + (int(cell) if cell.isdigit() else 0))

    walk(n - 1, n - 1, 0)
    answer = [0, 0] if best < 0 else [best, ways % MOD]
    return answer
