def count_digit_one(n: int) -> int:
    total = 0
    place = 1
    while place <= n:
        digit = (n // place) % 10
        low = n % place
        if digit > 1:
            total += place
        elif digit == 1:
            total += low + 1
        place *= 10
    return total
