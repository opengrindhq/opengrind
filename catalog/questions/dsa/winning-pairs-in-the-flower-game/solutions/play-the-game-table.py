def flower_game(n, m):
    # win[x][y]: the player about to move wins with x flowers on one side and y on the other.
    win = [[False] * (m + 1) for _ in range(n + 1)]
    count = 0
    for x in range(n + 1):
        for y in range(m + 1):
            total = x + y  # flowers left
            wins = False  # none left: the other player has just taken the last one
            if total > 0:
                # One flower goes, from either side. The move is good if the other player then loses.
                wins = (x > 0 and not win[x - 1][y]) or (y > 0 and not win[x][y - 1])
            win[x][y] = wins
            if x >= 1 and y >= 1 and wins:
                count += 1
    return count
