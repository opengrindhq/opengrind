def max_product(nums: list[int]) -> int:
    # Wrong on purpose: the best answer starts at zero, which is only right when some run is not negative.
    best, hi, lo = 0, nums[0], nums[0]
    for x in nums[1:]:
        candidates = (x, hi * x, lo * x)
        hi, lo = max(candidates), min(candidates)
        best = max(best, hi)
    return best
