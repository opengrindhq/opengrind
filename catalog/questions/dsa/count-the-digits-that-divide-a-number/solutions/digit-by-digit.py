def count_digits(num: int) -> int:
    original = num
    count = 0
    while num > 0:
        digit = num % 10
        remainder = original % digit
        if remainder == 0:
            count += 1
        num //= 10
    return count
