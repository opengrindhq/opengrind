def min_increment_for_unique(nums: list[int]) -> int:
    # Wrong on purpose: charges one move for every copy after the first, as if each copy only needed one step.
    seen = set()
    extra = 0
    for x in nums:
        if x in seen:
            extra += 1
        seen.add(x)
    return extra
