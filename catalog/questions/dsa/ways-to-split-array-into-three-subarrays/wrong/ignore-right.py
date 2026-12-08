def ways_to_split(nums: list[int]) -> int:
    # Wrong on purpose: checks only that the left piece is no bigger than the middle piece.
    n = len(nums)
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    ways = 0
    for a in range(1, n - 1):
        for b in range(a + 1, n):
            left = prefix[a]
            mid = prefix[b] - prefix[a]
            if left <= mid:
                ways += 1
    return ways % (10**9 + 7)
