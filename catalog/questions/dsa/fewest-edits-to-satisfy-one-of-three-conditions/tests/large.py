"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    # Two random strings over all 26 letters at the length limit.
    a = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    b = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"a": a, "b": b}


def halves(rng):
    # Each string holds one end letter in its first half and the other end letter in its second half.
    return {"a": "z" * (N // 2) + "a" * (N // 2), "b": "a" * (N // 2) + "z" * (N // 2)}
