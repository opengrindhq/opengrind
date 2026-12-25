def get_factors(n):
    found = set()
    path = []

    def walk(left):
        for f in range(2, left):
            if left % f != 0:
                continue
            rest = left // f
            # Every order of one combination sorts the same way, so the set keeps it once.
            combo = tuple(sorted(path + [f, rest]))
            found.add(combo)
            path.append(f)
            walk(rest)
            path.pop()

    walk(n)
    return [list(combo) for combo in found]
