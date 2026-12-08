def power_of_two_subarrays(nums: list[int]) -> list[list[int]]:
    result = []
    for start in range(len(nums)):
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]
            if total > 0 and total & (total - 1) == 0:
                result.append([start, end])
    return result
