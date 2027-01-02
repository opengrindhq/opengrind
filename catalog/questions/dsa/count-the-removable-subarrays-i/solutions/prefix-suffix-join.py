def incremovable_subarray_count(nums: list[int]) -> int:
    n = len(nums)
    # p: the longest increasing prefix has p values. s: the longest increasing suffix starts at index s.
    p = 1
    while p < n and nums[p - 1] < nums[p]:
        p += 1
    s = n - 1
    while s > 0 and nums[s - 1] < nums[s]:
        s -= 1
    count = 0
    for l in range(min(p, n - 1) + 1):
        # found: how many removals starting at index l work.
        found = 0
        for r in range(l, n):
            if r + 1 < s:
                continue
            if l == 0 or r == n - 1 or nums[l - 1] < nums[r + 1]:
                found += 1
        count += found
    return count
