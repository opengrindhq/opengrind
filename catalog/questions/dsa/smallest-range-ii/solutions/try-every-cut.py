def smallest_range_ii(nums: list[int], k: int) -> int:
    values = sorted(nums)
    best = values[-1] - values[0]
    for split in range(len(values) - 1):
        shifted = [v + k for v in values[: split + 1]] + [v - k for v in values[split + 1 :]]
        best = min(best, max(shifted) - min(shifted))
    return best
