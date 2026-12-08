def number_of_arithmetic_slices(nums: list[int]) -> int:
    # Wrong on purpose: counts each stretch of equal gaps once, instead of every part inside it.
    n = len(nums)
    count = 0
    i = 0
    while i + 2 < n:
        gap = nums[i + 1] - nums[i]
        j = i + 1
        while j + 1 < n and nums[j + 1] - nums[j] == gap:
            j += 1
        if j - i >= 2:
            count += 1
        i = j
    return count
