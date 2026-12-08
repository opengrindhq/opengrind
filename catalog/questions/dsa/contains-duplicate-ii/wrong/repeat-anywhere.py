def contains_nearby_duplicate(nums, k):
    # Wrong on purpose: ignores k and answers yes for any repeated value.
    seen = set()
    for value in nums:
        if value in seen:
            return True
        seen.add(value)
    return False
