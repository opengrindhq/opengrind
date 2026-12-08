"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def sevens_run(rng):
    # One unbroken run of the key with the most letters: the answer is the largest for its length.
    return {"pressed_keys": "7" * N}


def random_keys(rng):
    # Digits from 2 to 9 at random, so the runs are short and mixed.
    return {"pressed_keys": "".join(str(rng.int(2, 9)) for _ in range(N))}


def long_runs(rng):
    # Blocks of one key, each up to twelve presses long, with a different key from one block to the next.
    out = []
    while len(out) < N:
        digit = str(rng.int(2, 9))
        out.extend(digit * rng.int(1, 12))
    return {"pressed_keys": "".join(out[:N])}
