def count_matching_subarrays(nums: list[int], pattern: list[int]) -> int:
    # Only the direction of each step matters: -1, 0 or 1.
    signs = [(b > a) - (b < a) for a, b in zip(nums, nums[1:])]
    m = len(pattern)
    # fail[i]: the length of the longest proper prefix of the pattern that also ends at position i.
    fail = [0] * m
    k = 0
    for i in range(1, m):
        while k and pattern[i] != pattern[k]:
            k = fail[k - 1]
        if pattern[i] == pattern[k]:
            k += 1
        fail[i] = k
    count = 0
    k = 0
    for s in signs:
        while k and s != pattern[k]:
            k = fail[k - 1]
        if s == pattern[k]:
            k += 1
        if k == m:
            count += 1
            k = fail[k - 1]
    return count
