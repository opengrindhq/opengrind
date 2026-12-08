def flower_game(n, m):
    # win[a][b]: the player about to move wins when one side has a flowers and the other has b.
    win = [[False] * (m + 1) for _ in range(n + 1)]
    count = 0
    for a in range(n + 1):
        for b in range(m + 1):
            if a + b > 0:
                # Take one flower from either side; the opponent then faces a losing position.
                win[a][b] = (a > 0 and not win[a - 1][b]) or (b > 0 and not win[a][b - 1])
            if a >= 1 and b >= 1 and win[a][b]:
                count += 1
    return count
