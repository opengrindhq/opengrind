def max_total(days: int, window: int, costs: list[int]) -> int:
    total = 0
    for start in range(days):
        end = start + window - 1  # this day's range is start..end
        pick = start  # position of the costliest seen in the range
        for i in range(start + 1, end + 1):
            if costs[i] > costs[pick]:
                pick = i
        total += costs[pick]
    return total
