# The six ways to colour a pair: (colour of the left house, colour of the right house), never the same.
WAYS = [(0, 1), (0, 2), (1, 0), (1, 2), (2, 0), (2, 1)]


def min_cost(n: int, cost: list[list[int]]) -> int:
    # best[way]: the least total so far when the newest pair is coloured that way. Start with the outer pair.
    best = []
    for left, right in WAYS:
        best.append(cost[0][left] + cost[n - 1][right])
    for i in range(1, n // 2):
        j = n - 1 - i
        previous, best = best, []
        for way in range(6):
            left, right = WAYS[way]
            paint = cost[i][left] + cost[j][right]
            # House i - 1 can't share house i's colour, and house j + 1 can't share house j's.
            cheapest = min(previous[w] for w in range(6) if WAYS[w][0] != left and WAYS[w][1] != right)
            total = paint + cheapest
            best.append(total)
    answer = min(best)
    return answer
