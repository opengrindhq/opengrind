def find_max_k(nums: list[int]) -> int:
    # Wrong on purpose: falls back to 0 instead of -1 when no value has a partner.
    seen = set(nums)
    best = 0
    for x in nums:
        if x > 0 and -x in seen and x > best:
            best = x
    return best
