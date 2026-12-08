def stone_moves(stones: list[int]) -> list[int]:
    s = sorted(stones)
    n = len(s)
    # Most moves: at each end, the stone that stays put is the other end's neighbour,
    # and every empty spot inside the span gets one move.
    most = max(s[n - 2] - s[0] - (n - 2), s[n - 1] - s[1] - (n - 2))
    # Fewest moves: pick the window of stones that will stay, and move the rest into the gaps.
    least = n
    j = 0
    for i in range(n):
        while j + 1 < n and s[j + 1] - s[i] + 1 <= n:
            j += 1
        count = j - i + 1
        if count == n - 1 and s[j] - s[i] + 1 == n - 1:
            # n - 1 stones already in a block with one stone far away: two moves are needed
            moves = 2
        else:
            moves = n - count
        least = min(least, moves)
    return [least, most]
