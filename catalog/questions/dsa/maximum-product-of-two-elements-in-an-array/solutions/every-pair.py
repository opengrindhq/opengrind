def max_product(nums: list[int]) -> int:
    best = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            a = nums[i] - 1
            b = nums[j] - 1
            product = a * b
            best = max(best, product)
    return best
