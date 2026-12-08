def ways_to_split(nums: list[int]) -> int:
    # Wrong on purpose: for each left cut, counts only the first good middle cut.
    n = len(nums)
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    total = prefix[-1]
    ways = 0
    for a in range(1, n - 1):
        for b in range(a + 1, n):
            left = prefix[a]
            mid = prefix[b] - prefix[a]
            right = total - prefix[b]
            if left <= mid <= right:
                ways += 1
                break
    return ways % (10**9 + 7)
