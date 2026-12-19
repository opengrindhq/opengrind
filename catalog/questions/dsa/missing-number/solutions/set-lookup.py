def missing_number(nums):
    seen = set(nums)  # every value the list holds
    for v in range(len(nums) + 1):  # every value from 0 to n
        if v not in seen:
            return v
