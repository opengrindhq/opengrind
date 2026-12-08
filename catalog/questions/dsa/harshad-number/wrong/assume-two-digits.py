def sum_of_the_digits_of_harshad_number(x: int) -> int:
    # Wrong on purpose: assumes x has at most two digits, so 100 is summed as 10 and 0.
    digit_sum = x // 10 + x % 10
    return digit_sum if x % digit_sum == 0 else -1
