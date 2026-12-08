def single_number(nums: list[int]) -> int:
    # Wrong on purpose: a value seen a third time goes back into the set.
    seen = set()
    for x in nums:
        if x in seen:
            seen.remove(x)
        else:
            seen.add(x)
    return next(iter(seen))
