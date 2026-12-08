def max_strength(nums: list[int]) -> int:
    best = None
    n = len(nums)
    for mask in range(1, 1 << n):
        product = 1
        for i in range(n):
            if mask >> i & 1:
                product *= nums[i]
        if best is None or product > best:
            best = product
    return best
