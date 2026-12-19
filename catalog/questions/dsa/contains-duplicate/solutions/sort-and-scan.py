def contains_duplicate(nums: list[int]) -> bool:
    ordered = sorted(nums)  # a sorted copy: equal values end up side by side
    for i in range(1, len(ordered)):
        before = ordered[i - 1]
        value = ordered[i]
        if value == before:
            return True
    return False
