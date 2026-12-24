def count_digit_one(n: int) -> int:
    total = 0
    place = 1
    while place <= n:
        cycle = place * 10  # this place runs through 0 to 9 once per cycle
        high = n // cycle  # the digits above this place: complete rounds
        digit = (n // place) % 10  # the digit in this place
        low = n % place  # the digits below this place
        full = high * place
        if digit > 1:
            last = place
        elif digit == 1:
            last = low + 1
        else:
            last = 0
        total += full + last
        place = cycle
    return total
