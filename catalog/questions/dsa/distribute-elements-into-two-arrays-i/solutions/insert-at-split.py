def result_array(nums: list[int]) -> list[int]:
    result = [nums[0], nums[1]]
    split = 1  # first is result[:split], second is the rest
    for i in range(2, len(nums)):
        end_first, end_second = result[split - 1], result[-1]
        if end_first > end_second:
            result.insert(split, nums[i])  # all of second slides one place right
            split += 1
        else:
            result.append(nums[i])
    return result
