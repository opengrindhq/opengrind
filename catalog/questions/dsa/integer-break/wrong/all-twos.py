def integer_break(n):
    # Wrong on purpose: take twos off first, then multiply by what is left.
    product = 1
    left = n
    total = left
    while left > 4:
        product *= 2
        left -= 2
        total = product * left
    return total
