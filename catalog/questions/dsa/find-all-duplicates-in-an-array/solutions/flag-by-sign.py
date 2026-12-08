def find_duplicates(nums: list[int]) -> list[int]:
    result = []
    for k in range(len(nums)):
        i = abs(nums[k]) - 1
        if nums[i] < 0:
            result.append(i + 1)
        else:
            nums[i] = -nums[i]
    return result
