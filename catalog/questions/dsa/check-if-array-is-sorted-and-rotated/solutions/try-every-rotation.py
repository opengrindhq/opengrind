def check(nums: list[int]) -> bool:
    n = len(nums)
    for shift in range(n):
        rotated = nums[shift:] + nums[:shift]
        if all(rotated[i] <= rotated[i + 1] for i in range(n - 1)):
            return True
    return False
