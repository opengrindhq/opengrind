def reverse_square_even_digits(n: int) -> str:
    text = str(n)
    flipped = text[::-1]
    back = int(flipped)  # a number has no leading zeros, so they drop away here
    square = str(back * back)
    kept = []
    for digit in square:
        if digit in "02468":
            kept.append(digit)
    return " ".join(kept)
