"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_strings(rng):
    a = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    b = "".join(chr(97 + rng.int(0, 9)) for _ in range(N))
    return {"a": a, "b": b}


def no_shared(rng):
    # No letter of a appears in b, so every letter of a must be checked and rejected.
    return {"a": "a" * N, "b": "b" * N}


def last_shared(rng):
    # The only shared letter is the last letter of a.
    return {"a": "a" * (N - 1) + "z", "b": "z" * N}
