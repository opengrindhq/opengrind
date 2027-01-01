def count_bowl_subarrays(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for left in range(n - 2):
        inside = nums[left + 1]  # the tallest wall strictly between the two ends
        for right in range(left + 2, n):
            inside = max(inside, nums[right - 1])
            if inside < nums[left] and inside < nums[right]:
                count += 1
    return count
