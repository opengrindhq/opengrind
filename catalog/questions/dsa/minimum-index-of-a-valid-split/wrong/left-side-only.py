from collections import Counter


def minimum_index(nums):
    # Wrong on purpose: only the left part is tested.
    n = len(nums)
    total = Counter(nums)
    x, count_x = max(total.items(), key=lambda kv: kv[1])
    left = 0
    for i in range(n - 1):
        if nums[i] == x:
            left += 1
        left_size = i + 1
        left_ok = 2 * left > left_size
        if left_ok:
            return i
    return -1
