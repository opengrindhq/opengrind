from collections import deque


def max_total(days: int, window: int, costs: list[int]) -> int:
    best = deque()  # positions still worth waiting for, costs falling from front to back
    total = 0
    for i, cost in enumerate(costs):
        start = i - window + 1  # a day's range is start..i; below 0, the first range isn't full yet
        while best and costs[best[-1]] <= cost:
            beaten = best.pop()  # costs no more, and leaves the range sooner
        best.append(i)
        if best[0] < start:
            gone = best.popleft()  # out of range
        if start >= 0:
            total += costs[(pick := best[0])]  # the front is the costliest in range
    return total
