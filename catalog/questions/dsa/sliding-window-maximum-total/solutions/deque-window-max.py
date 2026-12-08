from collections import deque


def max_total(days: int, window: int, costs: list[int]) -> int:
    best = deque()  # positions, costs decreasing from front to back
    total = 0
    for i, cost in enumerate(costs):
        while best and costs[best[-1]] <= cost:
            best.pop()
        best.append(i)
        if best[0] <= i - window:
            best.popleft()
        if i >= window - 1:
            total += costs[best[0]]
    return total
