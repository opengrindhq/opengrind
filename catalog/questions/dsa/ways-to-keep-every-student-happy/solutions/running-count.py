def count_ways(nums: list[int]) -> int:
    n = len(nums)
    freq = [0] * (n + 1)
    for x in nums:
        freq[x] += 1
    ways = 0
    below = 0  # students whose threshold is under the current size
    for k in range(n + 1):
        if freq[k] == 0 and below == k:
            ways += 1
        below += freq[k]
    return ways
