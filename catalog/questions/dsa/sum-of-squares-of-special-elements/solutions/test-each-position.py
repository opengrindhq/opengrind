def sum_of_squares(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for position in range(1, n + 1):
        value = nums[position - 1]
        remainder = n % position
        if remainder == 0:
            total += value * value
    return total
