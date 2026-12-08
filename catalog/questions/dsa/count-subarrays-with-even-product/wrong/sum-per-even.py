def count_even_product_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: each even value adds every subarray containing it, so overlaps are counted twice.
    n = len(nums)
    total = 0
    for i, x in enumerate(nums):
        if x % 2 == 0:
            total += (i + 1) * (n - i)
    return total
