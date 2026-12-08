def find_numbers(nums):
    total = 0
    for value in nums:
        digits = 0
        while value > 0:
            value //= 10
            digits += 1
        if digits % 2 == 0:
            total += 1
    return total
