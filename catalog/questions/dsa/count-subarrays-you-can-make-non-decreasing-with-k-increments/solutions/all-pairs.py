def count_non_decreasing_subarrays(nums, k):
    n = len(nums)
    total = 0
    for left in range(n):
        highest = nums[left]
        cost = 0
        for right in range(left, n):
            if nums[right] > highest:
                highest = nums[right]
            cost += highest - nums[right]
            if cost > k:
                break
            total += 1
    return total
