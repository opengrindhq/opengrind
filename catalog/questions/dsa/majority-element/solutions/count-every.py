def majority_element(nums):
    for value in nums:
        if sum(1 for other in nums if other == value) > len(nums) // 2:
            return value
