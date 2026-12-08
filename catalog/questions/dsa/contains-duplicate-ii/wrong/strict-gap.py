def contains_nearby_duplicate(nums, k):
    # Wrong on purpose: the gap must be strictly less than k, so a pair exactly k apart is missed.
    last_seen = {}
    for i, value in enumerate(nums):
        if value in last_seen and i - last_seen[value] < k:
            return True
        last_seen[value] = i
    return False
