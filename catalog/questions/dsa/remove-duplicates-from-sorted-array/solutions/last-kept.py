def remove_duplicates(nums: list[int]) -> list[int]:
    kept: list[int] = []
    for value in nums:
        if not kept or kept[-1] != value:
            kept.append(value)
    return kept
