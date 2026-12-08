def reverse_square_even_digits(n: int) -> str:
    r = int(str(n)[::-1])
    s = str(r * r)
    return ' '.join(c for c in s if c in '02468')
