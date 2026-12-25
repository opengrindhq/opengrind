def target_indices(nums: list[int], target: int) -> list[int]:
    ordered = sorted(nums)
    positions = []
    for i, v in enumerate(ordered):
        if v == target:
            positions.append(i)
    return positions
