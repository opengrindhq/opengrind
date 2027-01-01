MOD = 1_000_000_007


def count_good_partitions(nums: list[int]) -> int:
    n = len(nums)
    left = set()
    ways = 1
    for i in range(n - 1):  # the gap just after position i
        left.add(nums[i])
        twin = 0  # a value found on both sides; 0 means none, since values start at 1
        for j in range(i + 1, n):
            if nums[j] in left:
                twin = nums[j]
                break
        if twin == 0:
            ways = ways * 2 % MOD
    return ways
