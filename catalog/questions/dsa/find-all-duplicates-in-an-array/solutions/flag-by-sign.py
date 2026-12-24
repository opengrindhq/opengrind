def find_duplicates(nums: list[int]) -> list[int]:
    result = []
    for k in range(len(nums)):
        x = abs(nums[k])
        i = x - 1
        if nums[i] < 0:
            result.append(x)
        else:
            nums[i] = -nums[i]
    return result
