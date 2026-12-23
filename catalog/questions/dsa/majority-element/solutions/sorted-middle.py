def majority_element(nums):
    ordered = sorted(nums)
    middle = len(nums) // 2
    return ordered[middle]
