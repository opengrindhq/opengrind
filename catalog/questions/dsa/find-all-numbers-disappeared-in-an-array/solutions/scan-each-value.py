def find_disappeared_numbers(nums: list[int]) -> list[int]:
    return [v for v in range(1, len(nums) + 1) if v not in nums]
