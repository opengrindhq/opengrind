def rearrange_array(nums: list[int]) -> list[int]:
    result = [0] * len(nums)
    even = 0  # the next free even place, for a positive value
    odd = 1  # the next free odd place, for a negative value
    for i in range(len(nums)):
        if nums[i] > 0:
            result[even] = nums[i]
            even += 2
        else:
            result[odd] = nums[i]
            odd += 2
    return result
