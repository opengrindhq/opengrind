def count_even(num: int) -> int:
    count = 0
    for x in range(1, num + 1):
        digit_sum = 0
        rest = x
        while rest:
            digit_sum += rest % 10
            rest //= 10
        if digit_sum % 2 == 0:
            count += 1
    return count
