def minimum_cost(nums: list[int]) -> int:
    lowest = second = float("inf")
    for i in range(1, len(nums)):
        value = nums[i]
        if value < lowest:
            lowest, second = value, lowest
        elif value < second:
            second = value
    total = nums[0] + lowest + second
    return total
