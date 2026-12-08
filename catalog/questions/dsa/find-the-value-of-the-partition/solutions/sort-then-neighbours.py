def find_value_of_partition(nums):
    ordered = sorted(nums)
    return min(ordered[i + 1] - ordered[i] for i in range(len(ordered) - 1))
