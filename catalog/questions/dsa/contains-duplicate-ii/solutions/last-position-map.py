def contains_nearby_duplicate(nums: list[int], k: int) -> bool:
    last_seen: dict[int, int] = {}
    for i, value in enumerate(nums):
        last = last_seen.get(value)  # the nearest earlier copy, if there is one
        if last is not None:
            gap = i - last
            if gap <= k:
                return True
        last_seen[value] = i
    return False
