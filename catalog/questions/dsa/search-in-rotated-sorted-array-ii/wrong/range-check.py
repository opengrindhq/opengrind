def search(nums: list[int], target: int) -> bool:
    # Wrong on purpose: says yes whenever the target lies between the smallest and largest values.
    return min(nums) <= target <= max(nums)
