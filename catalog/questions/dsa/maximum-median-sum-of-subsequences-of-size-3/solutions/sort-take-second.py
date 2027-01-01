def max_median_sum(nums: list[int]) -> int:
    ordered = sorted(nums)
    n = len(ordered)
    total = 0
    for i in range(n // 3):
        mid = n - 2 - 2 * i  # its larger neighbour, at mid + 1, is the partner above it
        median = ordered[mid]
        total += median
    return total
