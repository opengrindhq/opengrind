def sum_of_the_digits_of_harshad_number(x: int) -> int:
    digit_sum = 0
    rest = x
    while rest > 0:
        digit_sum += rest % 10
        rest //= 10
    return digit_sum if x % digit_sum == 0 else -1
