def max_product(nums: list[int]) -> int:
    best = nums[0]
    n = len(nums)
    for i in range(n):
        product = 1
        for j in range(i, n):
            product *= nums[j]
            best = max(best, product)
    return best
