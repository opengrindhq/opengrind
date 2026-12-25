def find_numbers(nums):
    total = 0
    for number in nums:
        rest = number
        digits = 0
        while rest > 0:
            rest //= 10
            digits += 1
        if digits % 2 == 0:
            total += 1
    return total
