def group_duplicate_indices(nums: list[int]) -> list[list[int]]:
    positions = {}
    for i, value in enumerate(nums):
        spots = positions.setdefault(value, [])
        spots.append(i)
    rows = []
    for key in sorted(positions):
        spots = positions[key]
        if len(spots) > 1:
            rows.append([key] + spots)
    return rows
