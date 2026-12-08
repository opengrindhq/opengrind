def missing_number(nums):
    seen = set(nums)
    for v in range(len(nums) + 1):
        if v not in seen:
            return v
