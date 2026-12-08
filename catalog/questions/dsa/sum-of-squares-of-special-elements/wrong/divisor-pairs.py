def sum_of_squares(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    i = 1
    while i * i <= n:
        if n % i == 0:
            total += nums[i - 1] ** 2
            total += nums[n // i - 1] ** 2
        i += 1
    return total
