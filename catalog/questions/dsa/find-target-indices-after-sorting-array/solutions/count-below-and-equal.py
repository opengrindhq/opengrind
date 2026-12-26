def target_indices(nums: list[int], target: int) -> list[int]:
    below = 0
    equal = 0
    for v in nums:
        if v < target:
            below += 1
        elif v == target:
            equal += 1
    positions = []
    for i in range(equal):
        positions.append(below + i)
    return positions
