def count_even_product_subarrays(nums: list[int]) -> int:
    count = 0
    n = len(nums)
    for start in range(n):
        has_even = False
        for end in range(start, n):
            if nums[end] % 2 == 0:
                has_even = True
            if has_even:
                count += 1
    return count
