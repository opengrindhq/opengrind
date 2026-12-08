def max_total_value(nums: list[int], k: int) -> int:
    return k * (max(nums) - min(nums))
