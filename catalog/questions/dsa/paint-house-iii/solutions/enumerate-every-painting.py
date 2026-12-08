def min_cost(houses: list[int], cost: list[list[int]], m: int, n: int, target: int) -> int:
    best = [float("inf")]

    def walk(i, previous, runs, total):
        if i == m:
            if runs == target:
                best[0] = min(best[0], total)
            return
        if houses[i]:
            choices = [(houses[i], 0)]
        else:
            choices = [(colour, cost[i][colour - 1]) for colour in range(1, n + 1)]
        for colour, price in choices:
            walk(i + 1, colour, runs + (colour != previous), total + price)

    walk(0, 0, 0, 0)
    return -1 if best[0] == float("inf") else best[0]
