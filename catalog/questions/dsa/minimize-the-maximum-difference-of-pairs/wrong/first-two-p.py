def minimize_max(nums: list[int], p: int) -> int:
    # Wrong on purpose: takes the 2p smallest values as they come, pairs them in order, and reports the widest gap.
    values = sorted(nums)[: 2 * p]
    return max((values[i + 1] - values[i] for i in range(0, len(values), 2)), default=0)
