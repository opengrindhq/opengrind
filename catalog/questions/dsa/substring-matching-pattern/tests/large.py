"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_match(rng):
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(50))
    i = rng.int(0, 20)
    j = rng.int(i + 4, 46)
    p = s[i:i + 4] + "*" + s[j:j + 4]
    return {"s": s, "p": p}


def random_pattern(rng):
    s = ''.join(chr(97 + rng.int(0, 2)) for _ in range(50))
    head = ''.join(chr(97 + rng.int(0, 2)) for _ in range(rng.int(1, 25)))
    tail = ''.join(chr(97 + rng.int(0, 2)) for _ in range(rng.int(1, 24)))
    return {"s": s, "p": head + "*" + tail}


def no_match(rng):
    return {"s": "a" * 50, "p": "a" * 24 + "*" + "b" * 25}
