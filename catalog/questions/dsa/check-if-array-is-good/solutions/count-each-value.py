def is_good(nums):
    n = max(nums)
    if len(nums) != n + 1:
        return False
    counts = [0] * (n + 1)
    for x in nums:
        counts[x] += 1
    for v in range(1, n):
        if counts[v] != 1:
            return False
    return counts[n] == 2
