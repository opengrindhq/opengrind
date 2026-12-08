def num_subarray_bounded_max(nums, left, right):
    total = 0
    for start in range(len(nums)):
        largest = -1
        for end in range(start, len(nums)):
            largest = max(largest, nums[end])
            if left <= largest <= right:
                total += 1
    return total
