def remove_duplicates(nums: list[int]) -> list[int]:
    kept: list[int] = []
    for value in nums:
        if value not in kept:
            kept.append(value)
    return kept
