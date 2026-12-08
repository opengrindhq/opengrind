def total_hamming_distance(nums: list[int]) -> int:
    # Wrong on purpose: looks at the lowest 20 columns only.
    n = len(nums)
    total = 0
    for bit in range(20):
        ones = sum((x >> bit) & 1 for x in nums)
        total += ones * (n - ones)
    return total
