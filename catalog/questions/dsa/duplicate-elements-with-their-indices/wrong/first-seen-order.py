def group_duplicate_indices(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: rows come back in first-seen order, not sorted by value.
    positions = {}
    for i, value in enumerate(nums):
        positions.setdefault(value, []).append(i)
    return [[value] + idx for value, idx in positions.items() if len(idx) > 1]
