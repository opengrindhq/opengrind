def count_triplets(nums, target):
    nums = sorted(nums)
    n = len(nums)
    total = 0
    for i in range(n - 2):
        left, right = i + 1, n - 1
        while left < right:
            if nums[i] + nums[left] + nums[right] < target:
                # Every right position from left + 1 to right also works with this left value.
                total += right - left
                left += 1
            else:
                right -= 1
    return total
