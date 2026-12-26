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
    found = set()
    for a in px:
        for b in py:
            total = a + b
            if total <= bound:
                found.add(total)
    return sorted(found)
