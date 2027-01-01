def maximum_amount(coins: list[list[int]]) -> int:
    NEG = float("-inf")  # No route gets here with exactly this many tools used.
    m, n = len(coins), len(coins[0])
    # One entry for each column: the best totals with 0, 1 and 2 tools used.
    prev = [[NEG] * 3 for _ in range(n)]
    for i in range(m):
        cur = [[NEG] * 3 for _ in range(n)]
        for j in range(n):
            v = coins[i][j]
            above = prev[j]
            left = cur[j - 1] if j > 0 else [NEG] * 3
            if i == 0 and j == 0:
                arrive = [0, NEG, NEG]
            else:
                arrive = [max(above[0], left[0]), max(above[1], left[1]), max(above[2], left[2])]
            # Take the cell's number, and the count stays the same.
            take = [arrive[0] + v, arrive[1] + v, arrive[2] + v]
            # Or stop the robber: the total stays the same, and the count goes up by one.
            stop = [NEG, arrive[0], arrive[1]] if v < 0 else [NEG] * 3
            best = [max(take[0], stop[0]), max(take[1], stop[1]), max(take[2], stop[2])]
            cur[j] = best
        prev = cur
    return max(prev[n - 1])
