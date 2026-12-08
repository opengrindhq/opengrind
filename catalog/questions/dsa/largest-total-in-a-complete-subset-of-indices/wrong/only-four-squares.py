def maximum_sum(nums: list[int]) -> int:
    # Wrong on purpose: only the square factor 4 is stripped, so odd squares such as 9 are never removed.
    sums = {}
    for i, value in enumerate(nums, 1):
        key = i
        while key % 4 == 0:
            key //= 4
        sums[key] = sums.get(key, 0) + value
    return max(sums.values())
