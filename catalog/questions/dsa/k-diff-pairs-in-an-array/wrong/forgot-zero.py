def find_pairs(nums: list[int], k: int) -> int:
    # Wrong on purpose: treats a gap of zero like any other gap, so every value counts.
    seen = set(nums)
    return sum(1 for x in seen if x + k in seen)
