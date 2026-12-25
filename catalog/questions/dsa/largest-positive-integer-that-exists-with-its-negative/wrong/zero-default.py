def find_max_k(nums: list[int]) -> int:
    # Wrong on purpose: falls back to 0 instead of -1 when no positive value has its opposite in the list.
    seen = set(nums)
    best = 0
    for x in nums:
        opposite = -x
        found = x > 0 and opposite in seen
        if found and x > best:
            best = x
    return best
