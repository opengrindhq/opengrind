def leaders(nums: list[int]) -> list[int]:
    result = []
    max_right = None
    for i in range(len(nums) - 1, -1, -1):
        if max_right is None or nums[i] > max_right:
            result.append(nums[i])
            max_right = nums[i]
    result.reverse()
    return result
