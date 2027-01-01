def result_array(nums: list[int]) -> list[int]:
    first, second = [nums[0]], [nums[1]]
    for i in range(2, len(nums)):
        end_first, end_second = first[-1], second[-1]
        if end_first > end_second:
            first.append(nums[i])
        else:
            second.append(nums[i])
    result = first + second
    return result
