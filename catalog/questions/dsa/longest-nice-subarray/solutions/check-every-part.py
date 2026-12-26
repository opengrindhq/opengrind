def longest_nice_subarray(nums):
    best = 0
    n = len(nums)
    for start in range(n):
        for end in range(start, n):
            nice = all(nums[a] & nums[b] == 0 for a in range(start, end + 1) for b in range(a + 1, end + 1))
            if nice:
                length = end - start + 1
                best = max(best, length)
    return best
