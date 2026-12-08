def optimal_division(nums):
    # Wrong on purpose: wraps the tail in brackets whenever there is more than one number.
    if len(nums) == 1:
        return str(nums[0])
    rest = "/".join(str(x) for x in nums[1:])
    return f"{nums[0]}/({rest})"
