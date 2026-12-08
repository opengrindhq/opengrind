def rearrange_array(nums):
    result = sorted(nums)
    for i in range(1, len(result) - 1, 2):
        result[i], result[i + 1] = result[i + 1], result[i]
    return result
