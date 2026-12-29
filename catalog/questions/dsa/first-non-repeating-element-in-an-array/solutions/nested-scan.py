def first_unique(nums: list[int]) -> int:
    for value in nums:
        count = 0
        for other in nums:  # reads the whole list
            if other == value:
                count += 1
        if count == 1:
            return value
    return -1
