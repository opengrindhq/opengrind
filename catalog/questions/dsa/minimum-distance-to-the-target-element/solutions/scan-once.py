def get_min_distance(nums: list[int], target: int, start: int) -> int:
    return min(abs(i - start) for i, value in enumerate(nums) if value == target)
