"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def mixed_100(rng):
    chars = []
    while len(chars) < N:
        code = rng.int(33, 122)
        if code != 34 and code != 92:
            chars.append(chr(code))
    return {"s": "".join(chars)}


def letters_100(rng):
    chars = []
    for _ in range(N):
        k = rng.int(0, 51)
        chars.append(chr(65 + k) if k < 26 else chr(97 + k - 26))
    return {"s": "".join(chars)}


def symbols_100(rng):
    chars = []
    while len(chars) < N:
        code = rng.int(33, 64)
        if code != 34:
            chars.append(chr(code))
    return {"s": "".join(chars)}
