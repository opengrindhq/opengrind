def reverse_square_even_digits(n: int) -> str:
    # Wrong on purpose: zero is left out of the even digits.
    r = int(str(n)[::-1])
    s = str(r * r)
    return ' '.join(c for c in s if c in '2468')
