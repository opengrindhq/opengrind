def reverse_square_even_digits(n: int) -> str:
    back = 0
    rest = n
    while rest > 0:
        taken = rest % 10
        back = back * 10 + taken
        rest //= 10
    square = back * back
    if square == 0:
        return "0"  # the loop below would find no digits in 0
    kept = ""
    left = square
    while left > 0:
        digit = left % 10
        if digit % 2 == 0:
            # The digits come out last first, so each one goes in front.
            kept = str(digit) if kept == "" else str(digit) + " " + kept
        left //= 10
    return kept
