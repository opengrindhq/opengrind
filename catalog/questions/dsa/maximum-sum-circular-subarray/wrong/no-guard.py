def max_subarray_sum_circular(nums):
    total = nums[0]
    cur_max = best_max = nums[0]
    cur_min = best_min = nums[0]
    for i in range(1, len(nums)):
        total += nums[i]
        cur_max = max(nums[i], cur_max + nums[i])
        best_max = max(best_max, cur_max)
        grown_min = cur_min + nums[i]
        cur_min = min(nums[i], grown_min)
        best_min = min(best_min, cur_min)
    rest = total - best_min
    return max(best_max, rest)
