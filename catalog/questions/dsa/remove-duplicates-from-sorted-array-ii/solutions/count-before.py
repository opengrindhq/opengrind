def remove_duplicates(nums: list[int]) -> list[int]:
    kept = []
    for i, x in enumerate(nums):
        if nums[:i].count(x) < 2:
            kept.append(x)
    return kept
