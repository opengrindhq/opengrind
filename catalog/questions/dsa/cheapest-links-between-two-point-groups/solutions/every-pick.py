def connect_two_groups(cost: list[list[int]]) -> int:
    rows, cols = len(cost), len(cost[0])
    # cheapest[j]: the least price of any link to second-group point j
    cheapest = [min(row[j] for row in cost) for j in range(cols)]
    picks = [0] * rows
    best = [float("inf")]

    def pick(i, paid):
        if i == rows:
            # a second-group point that nobody picked takes its own cheapest link
            extra = 0
            for j in range(cols):
                if j not in picks:
                    extra += cheapest[j]
            total = paid + extra
            best[0] = min(best[0], total)
            return
        for j in range(cols):
            picks[i] = j
            pick(i + 1, paid + cost[i][j])

    pick(0, 0)
    return best[0]
