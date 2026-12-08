"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_string(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def all_same(rng):
    # The whole string is one run: the answer is the full length.
    return {"s": "q" * N}


def long_runs(rng):
    # Letters a to y at random, with one long run of z planted in the middle, so the best stretch is inside.
    letters = [chr(97 + rng.int(0, 24)) for _ in range(N)]
    start = rng.int(100, 300)
    for i in range(start, start + 150):
        letters[i] = "z"
    return {"s": "".join(letters)}
