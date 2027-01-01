def count_even_product_subarrays(nums: list[int]) -> int:
    total = 0
    odd_run = 0
    for i, x in enumerate(nums):
        if x % 2 == 0:
            odd_run = 0
        else:
            odd_run += 1
        ends_here = i + 1
        even_here = ends_here - odd_run
        total += even_here
    return total
