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

    # Wrong on purpose: a sum equal to the bound is dropped.
    found = set()
    for a in powers(x):
        for b in powers(y):
            if a + b < bound:
                found.add(a + b)
    return sorted(found)
