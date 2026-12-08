def optimal_division(nums):
    if len(nums) <= 2:
        return "/".join(str(x) for x in nums)
    rest = "/".join(str(x) for x in nums[1:])
    return f"{nums[0]}/({rest})"
