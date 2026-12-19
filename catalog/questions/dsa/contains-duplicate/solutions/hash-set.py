def contains_duplicate(nums: list[int]) -> bool:
    seen = set()  # every value passed so far
    for i, x in enumerate(nums):
        if x in seen:
            return True
        seen.add(x)
    return False
