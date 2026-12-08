def find132pattern(nums: list[int]) -> bool:
    # Wrong on purpose: uses the smallest value anywhere in the list as the low value.
    low = min(nums)
    n = len(nums)
    for j in range(n):
        for k in range(j + 1, n):
            if low < nums[k] < nums[j]:
                return True
    return False
