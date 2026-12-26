from collections import Counter


def minimum_index(nums):
    n = len(nums)
    # Only one value can dominate both parts: the one that dominates the whole list. So find it first.
    total = Counter(nums)
    x, count_x = max(total.items(), key=lambda kv: kv[1])
    left = 0
    for i in range(n - 1):
        if nums[i] == x:
            left += 1
        right = count_x - left
        left_size = i + 1
        right_size = n - left_size
        left_ok = 2 * left > left_size
        right_ok = 2 * right > right_size
        if left_ok and right_ok:
            return i
    return -1
