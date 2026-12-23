def search_range(nums: list[int], target: int) -> list[int]:
    positions = []
    for i, value in enumerate(nums):
        if value == target:
            positions.append(i)
    if not positions:
        return [-1, -1]
    return [positions[0], positions[-1]]
