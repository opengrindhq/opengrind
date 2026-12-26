def sum_of_squares(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    position = 1
    while position * position <= n:
        value = nums[position - 1]
        remainder = n % position
        if remainder == 0:
            partner = n // position
            partner_value = nums[partner - 1]
            total += value * value
            total += partner_value * partner_value
        position += 1
    return total
