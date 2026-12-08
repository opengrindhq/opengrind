def min_xor(nums: list[int]) -> int:
    ordered = sorted(nums)
    return min(a ^ b for a, b in zip(ordered, ordered[1:]))
