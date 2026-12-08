def count_ways(nums: list[int]) -> int:
    # Wrong on purpose: never checks whether a threshold equals the group size.
    n = len(nums)
    freq = [0] * (n + 1)
    for x in nums:
        freq[x] += 1
    ways = 0
    below = 0
    for k in range(n + 1):
        if below == k:
            ways += 1
        below += freq[k]
    return ways
