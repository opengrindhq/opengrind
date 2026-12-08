def subarrays_div_by_k(nums, k):
    total = 0
    for start in range(len(nums)):
        running = 0
        for end in range(start, len(nums)):
            running += nums[end]
            if running % k == 0:
                total += 1
    return total
