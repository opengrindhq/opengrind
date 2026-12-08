# Wrong on purpose: a sum equal to the target is counted as well.
def count_triplets(nums, target):
    nums = sorted(nums)
    n = len(nums)
    total = 0
    for i in range(n - 2):
        left, right = i + 1, n - 1
        while left < right:
            if nums[i] + nums[left] + nums[right] <= target:
                total += right - left
                left += 1
            else:
                right -= 1
    return total
