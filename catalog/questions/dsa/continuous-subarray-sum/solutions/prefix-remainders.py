def check_subarray_sum(nums, k):
    first_seen = {0: -1}  # remainder -> earliest index where the running total had it
    total = 0
    for i, value in enumerate(nums):
        total = (total + value) % k
        if total not in first_seen:
            first_seen[total] = i
        elif i - first_seen[total] >= 2:
            return True
    return False
