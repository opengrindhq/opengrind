def maximum_product(nums: list[int]) -> int:
    n = len(nums)
    best = None
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                product = nums[i] * nums[j] * nums[k]
                if best is None or product > best:
                    best = product
    return best
