def group_duplicate_indices(nums: list[int]) -> list[list[int]]:
    values = sorted(set(nums))
    rows = []
    for value in values:
        positions = []
        for i in range(len(nums)):
            if nums[i] == value:
                positions.append(i)
        if len(positions) > 1:
            rows.append([value] + positions)
    return rows
