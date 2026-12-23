def check_subarray_sum(nums, k):
    first_seen = {0: -1}  # remainder -> first index where the running total left it; -1 is before the list
    total = 0
    for i, value in enumerate(nums):
        total += value
        remainder = total % k
        if remainder not in first_seen:
            first_seen[remainder] = i
        first = first_seen[remainder]
        length = i - first  # how many numbers were added since then; 0 when the remainder is new
        if length >= 2:
            return True
    return False
