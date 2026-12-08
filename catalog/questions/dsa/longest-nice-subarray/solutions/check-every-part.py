def longest_nice_subarray(nums):
    best = 0
    n = len(nums)
    for i in range(n):
        for j in range(i, n):
            part = nums[i:j + 1]
            if all(part[a] & part[b] == 0 for a in range(len(part)) for b in range(a + 1, len(part))):
                best = max(best, j - i + 1)
    return best
