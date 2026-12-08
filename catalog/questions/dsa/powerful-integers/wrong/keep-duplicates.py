def powerful_integers(x, y, bound):
    def powers(base):
        out = []
        p = 1
        while p <= bound:
            out.append(p)
            if base == 1:
                break
            p *= base
        return out

    # Wrong on purpose: keeps every combination, so a value that several combinations reach repeats.
    found = []
    for a in powers(x):
        for b in powers(y):
            if a + b <= bound:
                found.append(a + b)
    return found
