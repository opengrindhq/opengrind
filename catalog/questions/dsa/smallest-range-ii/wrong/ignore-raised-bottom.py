def smallest_range_ii(nums: list[int], k: int) -> int:
    # Wrong on purpose: the lowest result is always the first number after the cut, moved down.
    values = sorted(nums)
    n = len(values)
    best = values[-1] - values[0]
    for i in range(n - 1):
        low = values[i + 1] - k
        high = max(values[i] + k, values[-1] - k)
        best = min(best, high - low)
    return best
