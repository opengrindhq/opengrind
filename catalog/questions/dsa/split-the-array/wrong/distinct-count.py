def is_possible_to_split(nums: list[int]) -> bool:
    return len(set(nums)) >= len(nums) // 2
