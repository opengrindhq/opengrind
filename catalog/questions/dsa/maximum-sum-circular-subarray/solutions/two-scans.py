def max_subarray_sum_circular(nums):
    total = nums[0]
    cur_max = best_max = nums[0]
    cur_min = best_min = nums[0]
    for x in nums[1:]:
        total += x
        cur_max = max(x, cur_max + x)
        best_max = max(best_max, cur_max)
        cur_min = min(x, cur_min + x)
        best_min = min(best_min, cur_min)
    # Every number negative: the smallest run is the whole ring, and only a straight run is allowed.
    if best_max < 0:
        return best_max
    return max(best_max, total - best_min)
