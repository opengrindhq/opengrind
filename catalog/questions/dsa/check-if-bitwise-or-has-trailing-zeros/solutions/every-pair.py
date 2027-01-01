def has_trailing_zeros(nums):
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            first = nums[i]
            second = nums[j]
            both = first | second
            if both % 2 == 0:
                return True
    return False
