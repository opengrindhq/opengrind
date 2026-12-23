def check(nums: list[int]) -> bool:
    n = len(nums)
    for shift in range(n):
        rotated = nums[shift:] + nums[:shift]
        in_order = True
        for i in range(n - 1):
            value = rotated[i]
            after = rotated[i + 1]
            if value > after:
                in_order = False
                break
        if in_order:
            return True
    return False
