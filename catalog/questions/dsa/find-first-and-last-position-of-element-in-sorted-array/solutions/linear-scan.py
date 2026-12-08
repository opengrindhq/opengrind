def search_range(nums: list[int], target: int) -> list[int]:
    positions = [i for i, value in enumerate(nums) if value == target]
    if not positions:
        return [-1, -1]
    return [positions[0], positions[-1]]
