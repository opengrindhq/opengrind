def sum_of_the_digits_of_harshad_number(x: int) -> int:
    digit_sum = 0
    rest = x
    while rest > 0:
        digit = rest % 10
        digit_sum += digit
        rest //= 10
    reached = 0
    while reached < x:
        reached += digit_sum
    return digit_sum if reached == x else -1
