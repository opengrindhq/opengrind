def max_subarray_sum_circular(nums):
    total = nums[0]
    cur_max = best_max = nums[0]  # largest total of a run ending at number i, and the largest so far
    cur_min = best_min = nums[0]  # the same for the smallest
    for i in range(1, len(nums)):
        total += nums[i]
        grown_max = cur_max + nums[i]
        cur_max = max(nums[i], grown_max)
        best_max = max(best_max, cur_max)
        grown_min = cur_min + nums[i]
        cur_min = min(nums[i], grown_min)
        best_min = min(best_min, cur_min)
    # Every number negative: the smallest run is the whole ring, and taking it out leaves no numbers.
    if best_max < 0:
        return best_max
    rest = total - best_min  # what is left of the ring without its smallest run
    return max(best_max, rest)
