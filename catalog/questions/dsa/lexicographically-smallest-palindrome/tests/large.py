"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def mirrored_half(rng):
    # Half the letters are random and the other half mirrors them. The outer letter is then changed,
    # so the two ends disagree.
    half = [chr(97 + rng.int(0, 25)) for _ in range(N // 2)]
    s = half + half[::-1]
    s[0] = "a" if half[0] == "z" else "z"
    return {"s": "".join(s)}
