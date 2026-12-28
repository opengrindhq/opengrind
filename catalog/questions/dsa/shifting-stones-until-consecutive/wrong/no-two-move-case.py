def stone_moves(stones: list[int]) -> list[int]:
    # Wrong on purpose: counts every stone outside the best block as one move, and forgets
    # that a block of n - 1 stones with one far stone needs two moves.
    s = sorted(stones)
    n = len(s)
    most = max(s[n - 2] - s[0] - (n - 2), s[n - 1] - s[1] - (n - 2))
    least = n
    j = 0
    for i in range(n):
        end = s[i] + n - 1
        while j + 1 < n and s[j + 1] <= end:
            j += 1
        count = j - i + 1
        moves = n - count
        least = min(least, moves)
    return [least, most]
