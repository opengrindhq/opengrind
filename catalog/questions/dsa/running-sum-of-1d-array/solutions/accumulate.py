def running_sum(nums: list[int]) -> list[int]:
    result = []
    total = 0
    for value in nums:
        total += value
        result.append(total)
    return result
