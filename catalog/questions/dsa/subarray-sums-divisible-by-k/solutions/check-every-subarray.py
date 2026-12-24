def subarrays_div_by_k(nums, k):
    count = 0
    for start in range(len(nums)):
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]  # the sum of the piece from start to end
            remainder = total % k
            if remainder == 0:
                count += 1
    return count
