def longest_subarray(nums):
    best_and, best_len = 0, 0
    n = len(nums)
    for i in range(n):
        acc = -1  # all bits set, so the first AND keeps the first number
        for j in range(i, n):
            acc &= nums[j]
            if acc > best_and:
                best_and, best_len = acc, j - i + 1
            elif acc == best_and:
                best_len = max(best_len, j - i + 1)
    return best_len
