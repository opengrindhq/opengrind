def is_happy(n):
    # Wrong on purpose: gives up after four rounds.
    for _ in range(4):
        if n == 1:
            return True
        n = sum(int(d) ** 2 for d in str(n))
    return n == 1
