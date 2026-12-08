def tuple_same_product(nums):
    # Wrong on purpose: orders the two pairs but never the numbers inside each pair.
    ways = {}
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            p = nums[i] * nums[j]
            ways[p] = ways.get(p, 0) + 1
    return sum(k * (k - 1) for k in ways.values())
