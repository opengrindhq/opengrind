def min_cost(houses: list[int], cost: list[list[int]], m: int, n: int, target: int) -> int:
    INF = float("inf")
    best = [INF]

    def walk(i, previous, count, total):
        # Houses 0 to i - 1 are done: the last one has colour `previous`, and they make `count` neighborhoods for `total`.
        if i == m:
            cheapest = min(best[0], total) if count == target else best[0]
            best[0] = cheapest
            return
        for colour in [houses[i]] if houses[i] else range(1, n + 1):
            paid = 0 if houses[i] else cost[i][colour - 1]
            walk(i + 1, colour, count + (colour != previous), total + paid)

    walk(0, 0, 0, 0)
    answer = best[0]
    return -1 if answer == INF else answer
