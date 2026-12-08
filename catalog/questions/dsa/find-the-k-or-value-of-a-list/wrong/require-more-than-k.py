def find_k_or(nums: list[int], k: int) -> int:
    # Wrong on purpose: a bit needs more than k numbers, not at least k.
    result = 0
    for bit in range(31):
        count = sum(1 for x in nums if ((x >> bit) & 1) == 1)
        if count > k:
            result |= 1 << bit
    return result
