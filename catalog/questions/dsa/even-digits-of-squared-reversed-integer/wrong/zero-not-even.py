def reverse_square_even_digits(n: int) -> str:
    # Wrong on purpose: zero is left out of the even digits.
    back = int(str(n)[::-1])
    square = str(back * back)
    kept = []
    for digit in square:
        if digit in "2468":
            kept.append(digit)
    return " ".join(kept)
