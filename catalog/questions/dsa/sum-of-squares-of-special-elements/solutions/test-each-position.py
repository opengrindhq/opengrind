def sum_of_squares(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for position in range(1, n + 1):
        if n % position == 0:
            total += nums[position - 1] ** 2
    return total
