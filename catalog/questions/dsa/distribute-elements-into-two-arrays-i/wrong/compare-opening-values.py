def result_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: compares the first two numbers once and never updates the last elements.
    first, second = [nums[0]], [nums[1]]
    for i in range(2, len(nums)):
        if nums[0] > nums[1]:
            first.append(nums[i])
        else:
            second.append(nums[i])
    result = first + second
    return result
