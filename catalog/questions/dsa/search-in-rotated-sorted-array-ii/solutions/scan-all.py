def search(nums: list[int], target: int) -> bool:
    for value in nums:
        if value == target:
            return True
    return False
