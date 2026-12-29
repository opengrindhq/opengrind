def min_sum_after_halving(nums: list[int], k: int) -> int:
    # Wrong on purpose: halve the k largest once each, after a single sort.
    order = sorted(nums, reverse=True)
    values = list(order)
    for i in range(min(k, len(values))):
        size = values[i]
        half = size // 2
        saved = size - half
        values[i] = half
    total = sum(values)
    return total
