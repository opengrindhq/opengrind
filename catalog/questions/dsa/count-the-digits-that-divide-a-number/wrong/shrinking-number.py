def count_digits(num: int) -> int:
    count = 0
    while num > 0:
        digit = num % 10
        num //= 10
        remainder = num % digit
        if remainder == 0:
            count += 1
    return count
