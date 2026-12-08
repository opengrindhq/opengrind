"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def all_q(rng):
    # Every letter is Q, so almost the whole string has to be overwritten.
    return {"s": "Q" * N}


def random_letters(rng):
    letters = "QWER"
    return {"s": "".join(letters[rng.int(0, 3)] for _ in range(N))}
