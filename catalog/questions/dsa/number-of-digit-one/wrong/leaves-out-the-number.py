def count_digit_one(n: int) -> int:
    total = 0
    place = 1
    while place <= n:
        high = n // (place * 10)
        digit = (n // place) % 10
        low = n % place
        total += high * place
        if digit > 1:
            total += place
        elif digit == 1:
            total += low
        place *= 10
    return total
