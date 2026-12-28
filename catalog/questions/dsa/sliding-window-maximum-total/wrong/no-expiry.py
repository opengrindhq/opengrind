from collections import deque


def max_total(days: int, window: int, costs: list[int]) -> int:
    # Wrong on purpose: the front position is never dropped, even once it is out of range.
    best = deque()
    total = 0
    for i, cost in enumerate(costs):
        start = i - window + 1
        while best and costs[best[-1]] <= cost:
            best.pop()
        best.append(i)
        if start >= 0:
            total += costs[(pick := best[0])]
    return total
