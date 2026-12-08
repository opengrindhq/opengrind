def distinct_averages(nums: list[int]) -> int:
    # Wrong on purpose: whole-number division throws away the half of an average.
    ordered = sorted(nums)
    n = len(ordered)
    return len({(ordered[i] + ordered[n - 1 - i]) // 2 for i in range(n // 2)})
