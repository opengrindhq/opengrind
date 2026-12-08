def count_non_decreasing_subarrays(nums, k):
    # Wrong on purpose: each drop is priced against the element before it, not the highest value so far.
    n = len(nums)
    total = 0
    for left in range(n):
        cost = 0
        for right in range(left, n):
            if right > left:
                cost += max(0, nums[right - 1] - nums[right])
            if cost > k:
                break
            total += 1
    return total
