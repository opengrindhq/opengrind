def integer_break(n):
    # Wrong on purpose: always two pieces, as equal as possible.
    a = n // 2
    b = n - a
    return a * b
