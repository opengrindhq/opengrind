def running_sum(nums: list[int]) -> list[int]:
    result = []
    for i in range(len(nums)):
        total = sum(nums[: i + 1])  # start again from position 0
        result.append(total)
    return result
