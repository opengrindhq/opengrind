def missing_number(nums):
    # Wrong on purpose: only checks the values below n.
    present = set(nums)
    for v in range(len(nums)):
        if v not in present:
            return v
    return None
