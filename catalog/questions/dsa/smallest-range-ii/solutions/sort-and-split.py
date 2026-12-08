def smallest_range_ii(nums: list[int], k: int) -> int:
    values = sorted(nums)
    n = len(values)
    # Every value moving the same way leaves the spread unchanged.
    best = values[-1] - values[0]
    for i in range(n - 1):
        # Values up to index i go up by k; the rest go down by k.
        low = min(values[0] + k, values[i + 1] - k)
        high = max(values[i] + k, values[-1] - k)
        best = min(best, high - low)
    return best
