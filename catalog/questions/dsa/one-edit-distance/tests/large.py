"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"


def _text(rng, n):
    return "".join(ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(n))


def _other(rng, c):
    # A random character that differs from c.
    while True:
        d = ALPHABET[rng.int(0, len(ALPHABET) - 1)]
        if d != c:
            return d


def insert_middle(rng):
    # 9,999 characters, with one more inserted in the middle: t is the longest allowed length.
    s = _text(rng, 9999)
    pos = rng.int(1, 9998)
    return {"s": s, "t": s[:pos] + _other(rng, "") + s[pos:]}


def replace_middle(rng):
    # Both strings at the length limit, differing in one position.
    s = _text(rng, 10000)
    pos = rng.int(0, 9999)
    return {"s": s, "t": s[:pos] + _other(rng, s[pos]) + s[pos + 1:]}


def two_changes(rng):
    # Both strings at the length limit, differing in two far-apart positions.
    s = _text(rng, 10000)
    a = rng.int(0, 4999)
    b = rng.int(5000, 9999)
    t = s[:a] + _other(rng, s[a]) + s[a + 1:b] + _other(rng, s[b]) + s[b + 1:]
    return {"s": s, "t": t}
