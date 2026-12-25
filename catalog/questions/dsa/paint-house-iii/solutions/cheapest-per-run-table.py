def min_cost(houses: list[int], cost: list[list[int]], m: int, n: int, target: int) -> int:
    INF = float("inf")
    # before[c][k]: the least total up to the house before, which has colour c, with exactly k neighborhoods.
    # Row 0 and column 0 are never reached, so they stay at INF.
    before = [[INF] * (target + 1) for _ in range(n + 1)]
    for c in range(1, n + 1):
        if houses[0] in (0, c):
            before[c][1] = 0 if houses[0] else cost[0][c - 1]
    for i in range(1, m):
        now = [[INF] * (target + 1) for _ in range(n + 1)]
        for k in range(1, target + 1):
            # With one neighborhood fewer: the cheapest colour, and the cheapest of the other colours.
            cheapest = min(range(1, n + 1), key=lambda d: before[d][k - 1])
            second = min((d for d in range(n + 1) if d != cheapest), key=lambda d: before[d][k - 1])
            for c in range(1, n + 1):
                if houses[i] not in (0, c):
                    continue  # already painted another colour
                join = before[c][k]  # same colour as the house before: the count stays
                other = second if c == cheapest else cheapest
                start = before[other][k - 1]  # another colour: this house adds one to the count
                if min(join, start) < INF:
                    paid = 0 if houses[i] else cost[i][c - 1]
                    now[c][k] = total = paid + min(join, start)
        before = now
    answer = min(before[c][target] for c in range(1, n + 1))
    return -1 if answer == INF else answer
