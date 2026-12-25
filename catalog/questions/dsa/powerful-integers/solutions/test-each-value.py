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

    px, py = powers(x), powers(y)
    lookup = set(py)
    found = []
    for v in range(1, bound + 1):
        for a in px:
            rest = v - a
            if rest in lookup:
                found.append(v)
                break
    return found
