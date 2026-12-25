def find_max_k(nums: list[int]) -> int:
    seen = set(nums)
    best = -1
    for x in nums:
        opposite = -x
        # Only positive values count as k, and each one needs its opposite in the list.
        found = x > 0 and opposite in seen
        if found and x > best:
            best = x
    return best
