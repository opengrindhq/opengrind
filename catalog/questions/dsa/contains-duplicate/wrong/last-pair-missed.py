def contains_duplicate(nums):
    # Wrong on purpose: sorts, then checks neighbours, but stops one pair early.
    ordered = sorted(nums)
    for i in range(1, len(ordered) - 1):
        if ordered[i] == ordered[i - 1]:
            return True
    return False
