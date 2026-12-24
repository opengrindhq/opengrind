def remove_duplicates(nums: list[int]) -> list[int]:
    kept = []
    for i, x in enumerate(nums):
        copies = nums[:i].count(x)
        if copies < 2:
            kept.append(x)
    return kept
