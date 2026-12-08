def contains_nearby_duplicate(nums, k):
    last_seen = {}
    for i, value in enumerate(nums):
        if value in last_seen and i - last_seen[value] <= k:
            return True
        last_seen[value] = i
    return False
