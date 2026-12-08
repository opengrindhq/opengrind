def group_duplicate_indices(nums: list[int]) -> list[list[int]]:
    positions = {}
    for i, value in enumerate(nums):
        positions.setdefault(value, []).append(i)
    rows = []
    for value in sorted(positions):
        if len(positions[value]) > 1:
            rows.append([value] + positions[value])
    return rows
