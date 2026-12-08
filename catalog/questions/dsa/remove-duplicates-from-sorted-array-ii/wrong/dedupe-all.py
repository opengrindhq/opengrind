def remove_duplicates(nums: list[int]) -> list[int]:
    # Wrong on purpose: keeps one copy of each value, as if only one copy were allowed.
    kept = []
    for x in nums:
        if not kept or kept[-1] != x:
            kept.append(x)
    return kept
