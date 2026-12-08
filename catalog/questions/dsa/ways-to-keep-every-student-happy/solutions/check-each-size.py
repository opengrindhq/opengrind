def count_ways(nums: list[int]) -> int:
    n = len(nums)
    ways = 0
    for k in range(n + 1):
        picked = [x for x in nums if x < k]
        if len(picked) == k and all(x != k for x in nums):
            ways += 1
    return ways
