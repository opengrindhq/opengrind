def get_factors(n):
    found = set()

    def walk(left, path):
        for f in range(2, left):
            if left % f == 0:
                rest = left // f
                found.add(tuple(sorted(path + [f, rest])))
                walk(rest, path + [f])

    walk(n, [])
    return [list(combo) for combo in found]
