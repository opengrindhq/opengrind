def count_matching_subarrays(nums: list[int], pattern: list[int]) -> int:
    # The step between two neighbours is 1, 0 or -1, so a subarray matches when its steps equal the pattern.
    steps = [(nums[i + 1] > nums[i]) - (nums[i + 1] < nums[i]) for i in range(len(nums) - 1)]
    m = len(pattern)

    # fail[i] is the length of the longest proper prefix of pattern[:i + 1] that is also a suffix of it.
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
    for step in steps:
        while k and step != pattern[k]:
            k = fail[k - 1]
        if step == pattern[k]:
            k += 1
        if k == m:
            count += 1
            k = fail[k - 1]
    return count
