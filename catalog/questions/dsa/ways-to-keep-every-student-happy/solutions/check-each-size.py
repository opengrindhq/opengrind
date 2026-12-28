def count_ways(nums: list[int]) -> int:
    n = len(nums)
    ways = 0
    for k in range(n + 1):
        below = sum(1 for x in nums if x < k)  # students who must be picked
        equal = nums.count(k)  # students who can't be happy at this size
        if equal == 0 and below == k:
            ways += 1
    return ways
