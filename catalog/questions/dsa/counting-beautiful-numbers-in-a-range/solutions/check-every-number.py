def beautiful_numbers(l: int, r: int) -> int:
    count = 0
    for x in range(l, r + 1):
        digit_sum, product = 0, 1
        rest = x
        while rest > 0:
            digit_sum += rest % 10
            product *= rest % 10
            rest //= 10
        remainder = product % digit_sum
        if remainder == 0:
            count += 1
    return count
