def integer_break(n):
    # Wrong on purpose: take twos off first, then multiply by what is left.
    product = 1
    while n > 4:
        product *= 2
        n -= 2
    return product * n
