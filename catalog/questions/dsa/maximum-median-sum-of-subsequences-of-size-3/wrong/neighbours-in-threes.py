def max_median_sum(nums: list[int]) -> int:
    # Wrong on purpose: cuts the numbers, in order, into groups of three neighbours.
    ordered = sorted(nums)
    total = 0
    for i in range(1, len(ordered), 3):
        small = ordered[i - 1]
        median = ordered[i]
        large = ordered[i + 1]
        total += median
    return total
