def result_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: compares the first two numbers once and never updates the last elements.
    first, second = [nums[0]], [nums[1]]
    for x in nums[2:]:
        if nums[0] > nums[1]:
            first.append(x)
        else:
            second.append(x)
    return first + second
