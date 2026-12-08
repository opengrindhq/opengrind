N = 100_000


def random_budget(rng):
    a = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    b = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {'a': a, 'b': b, 'k': rng.int(0, 100_000)}


def exact_budget(rng):
    a = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    out = []
    for ch in a:
        if rng.int(0, 9) == 0:
            out.append(chr(97 + (ord(ch) - 97 + rng.int(1, 25)) % 26))
        else:
            out.append(ch)
    b = ''.join(out)
    k = sum(1 for x, y in zip(a, b) if x != y)
    return {'a': a, 'b': b, 'k': k}


def one_short_budget(rng):
    a = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    out = []
    for ch in a:
        if rng.int(0, 9) == 0:
            out.append(chr(97 + (ord(ch) - 97 + rng.int(1, 25)) % 26))
        else:
            out.append(ch)
    b = ''.join(out)
    k = sum(1 for x, y in zip(a, b) if x != y) - 1
    return {'a': a, 'b': b, 'k': k}
