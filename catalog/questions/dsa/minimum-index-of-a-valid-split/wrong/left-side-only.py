from collections import Counter


def minimum_index(nums):
    # Wrong on purpose: only the left side is checked for the dominant value.
    n = len(nums)
    total = Counter(nums)
    x, count_x = max(total.items(), key=lambda kv: kv[1])
    left = 0
    for i in range(n - 1):
        if nums[i] == x:
            left += 1
        if 2 * left > i + 1:
            return i
    return -1
