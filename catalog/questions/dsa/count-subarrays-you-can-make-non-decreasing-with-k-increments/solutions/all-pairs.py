def count_non_decreasing_subarrays(nums, k):
    n = len(nums)
    total = 0
    for left in range(n):
        highest = nums[left]
        cost = 0
        for right in range(left, n):
            if nums[right] > highest:
                highest = nums[right]
            lift = highest - nums[right]  # nums[right] must reach the highest value so far
            cost += lift
            if cost > k:
                break  # a longer subarray costs at least as much
            total += 1
    return total
