def optimal_division(nums):
    result = str(nums[0])
    if len(nums) == 1:
        return result
    if len(nums) == 2:
        return result + "/" + str(nums[1])
    # Every number after the first goes inside one bracket.
    result += "/("
    for i in range(1, len(nums)):
        num = nums[i]
        if i > 1:
            result += "/"
        result += str(num)
    result += ")"
    return result
