def powerful_integers(x, y, bound):
    # Wrong on purpose: each power of x is paired with the power of y that has the same exponent.
    found = set()
    for i in range(40):
        a, b = x ** i, y ** i
        if a + b <= bound:
            found.add(a + b)
    return sorted(found)
