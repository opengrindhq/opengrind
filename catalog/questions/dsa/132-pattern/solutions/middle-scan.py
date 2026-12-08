def find132pattern(nums: list[int]) -> bool:
    low = float("inf")  # smallest value to the left of the current high value
    n = len(nums)
    for j in range(n):
        for k in range(j + 1, n):
            if low < nums[k] < nums[j]:
                return True
        low = min(low, nums[j])
    return False
