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

    py = set(powers(y))
    px = powers(x)
    return [v for v in range(1, bound + 1) if any((v - a) in py for a in px)]
