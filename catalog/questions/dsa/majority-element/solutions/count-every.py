def majority_element(nums):
    half = len(nums) // 2
    for value in nums:
        count = 0
        for other in nums:
            if other == value:
                count += 1
        if count > half:
            return value
