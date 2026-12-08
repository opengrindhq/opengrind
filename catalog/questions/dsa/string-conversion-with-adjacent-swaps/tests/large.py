"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def small_random(rng):
    n = rng.int(2, 6)
    a = [chr(97 + rng.int(0, 3)) for _ in range(n)]
    b = list(a)
    rng.shuffle(b)
    return {"a": "".join(a), "b": "".join(b), "k": rng.int(1, n)}


def shuffled_row(rng):
    a = [chr(97 + rng.int(0, 4)) for _ in range(N)]
    b = list(a)
    rng.shuffle(b)
    return {"a": "".join(a), "b": "".join(b), "k": rng.int(2, 50)}


def raised_row(rng):
    # Each letter rises by up to three, never past z, so b is always reachable with k equal to 1.
    a = [rng.int(0, 25) for _ in range(N)]
    b = [min(25, v + rng.int(0, 3)) for v in a]
    return {"a": "".join(chr(97 + v) for v in a), "b": "".join(chr(97 + v) for v in b), "k": 1}


def all_raise(rng):
    # Every a becomes b in one bunch of N.
    return {"a": "a" * N, "b": "b" * N, "k": N}
