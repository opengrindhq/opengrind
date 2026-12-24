def find132pattern(nums: list[int]) -> bool:
    low = float("inf")  # the smallest value before j
    n = len(nums)
    for j in range(n):
        high = nums[j]
        for k in range(j + 1, n):
            if low < nums[k] < high:
                return True
        low = min(low, high)
    return False
