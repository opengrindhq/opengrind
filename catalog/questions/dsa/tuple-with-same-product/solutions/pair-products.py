def tuple_same_product(nums):
    ways = {}
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            p = nums[i] * nums[j]
            ways[p] = ways.get(p, 0) + 1
    return sum(4 * k * (k - 1) for k in ways.values())
