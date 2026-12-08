def count_digit_one(n: int) -> int:
    total = 0
    place = 1
    while place <= n:
        high = n // (place * 10)  # the digits above this column
        digit = (n // place) % 10  # the digit in this column
        low = n % place  # the digits below this column
        total += high * place
        if digit > 1:
            total += place
        elif digit == 1:
            total += low + 1
        place *= 10
    return total
