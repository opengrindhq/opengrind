def min_max_gap(values: list[int], k: int) -> int:
    n = len(values)
    kept = n - k  # how many values stay
    gaps = [values[i + 1] - values[i] for i in range(n - 1)]
    best = float("inf")
    for start in range(k + 1):
        end = start + kept - 1  # keep values[start..end]
        largest = gaps[start]
        for i in range(start + 1, end):
            largest = max(largest, gaps[i])
        best = min(best, largest)
    return best
