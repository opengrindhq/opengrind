def remove_duplicates(nums: list[int]) -> list[int]:
    kept = []
    for x in nums:
        # In a sorted list, a value is extra only when the two kept values before it are already equal to it.
        if len(kept) < 2 or kept[-2] != x:
            kept.append(x)
    return kept
