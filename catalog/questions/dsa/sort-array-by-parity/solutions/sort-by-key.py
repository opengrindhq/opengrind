def sort_array_by_parity(nums: list[int]) -> list[int]:
    return sorted(nums, key=lambda x: x % 2)
