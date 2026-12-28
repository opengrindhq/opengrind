def stone_moves(stones: list[int]) -> list[int]:
    s = sorted(stones)
    n = len(s)
    # Most moves: the first lift gives up the gap beside that end stone.
    # After it, every free spot between the other n - 1 stones is worth one move.
    most = max(s[n - 2] - s[0] - (n - 2), s[n - 1] - s[1] - (n - 2))
    # Fewest moves: pick the n spots to fill. Stones already there stay, and the rest move in.
    least = n
    j = 0
    for i in range(n):
        end = s[i] + n - 1
        while j + 1 < n and s[j + 1] <= end:
            j += 1
        count = j - i + 1
        if count == n - 1 and s[j] - s[i] + 1 == n - 1:
            moves = 2  # a solid block and one stray, which can't land at the block's edge
        else:
            moves = n - count
        least = min(least, moves)
    return [least, most]
