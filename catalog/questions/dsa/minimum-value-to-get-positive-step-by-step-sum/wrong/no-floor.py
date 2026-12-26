def min_start_value(nums: list[int]) -> int:
    # Wrong on purpose: lowest begins empty, so the starting point at 0 is never compared.
    total = 0
    lowest = None
    for value in nums:
        total += value
        lowest = total if lowest is None else min(lowest, total)
    return 1 - lowest
