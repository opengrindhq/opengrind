from collections import Counter


def minimum_index(nums):
    n = len(nums)
    # Only one value can dominate both halves, and it must dominate the whole list, so find that value first.
    total = Counter(nums)
    x, count_x = max(total.items(), key=lambda kv: kv[1])
    left = 0
    for i in range(n - 1):
        if nums[i] == x:
            left += 1
        right = count_x - left
        if 2 * left > i + 1 and 2 * right > n - 1 - i:
            return i
    return -1
