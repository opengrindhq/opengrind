def contains_duplicate(nums):
    # Wrong on purpose: remembers each value's absolute size, so 5 and -5 look like the same value.
    seen = set()
    for x in nums:
        if abs(x) in seen:
            return True
        seen.add(abs(x))
    return False
