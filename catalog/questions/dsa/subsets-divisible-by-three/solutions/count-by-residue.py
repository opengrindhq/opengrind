def count_groups(nums: list[int]) -> int:
    counts = [0, 0, 0]
    for value in nums:
        remainder = value % 3
        counts[remainder] += 1
    c0, c1, c2 = counts
    # p for a pair, t for a triple. The digits are the remainders in it.
    p00 = c0 * (c0 - 1) // 2
    p12 = c1 * c2
    t000 = c0 * (c0 - 1) * (c0 - 2) // 6
    t111 = c1 * (c1 - 1) * (c1 - 2) // 6
    t222 = c2 * (c2 - 1) * (c2 - 2) // 6
    t012 = c0 * c1 * c2
    total = p00 + p12 + t000 + t111 + t222 + t012
    return total
