def find_max_k(nums: list[int]) -> int:
    seen = set(nums)
    best = -1
    for x in nums:
        # Only positive values count as k, and each one needs its negative in the list.
        if x > 0 and -x in seen and x > best:
            best = x
    return best
