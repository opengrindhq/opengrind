def search(nums: list[int], target: int) -> bool:
    for i, value in enumerate(nums):
        if value == target:
            return True
    return False
