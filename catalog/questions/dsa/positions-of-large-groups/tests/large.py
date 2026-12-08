"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

def random_runs(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    chars = []
    while len(chars) < 1000:
        c = letters[rng.int(0, 25)]
        run_len = rng.int(1, 8)
        take = min(run_len, 1000 - len(chars))
        chars.extend([c] * take)
    return {"s": "".join(chars)}


def many_short_runs(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    chars = []
    while len(chars) < 1000:
        c = letters[rng.int(0, 25)]
        run_len = rng.int(1, 3)
        take = min(run_len, 1000 - len(chars))
        chars.extend([c] * take)
    return {"s": "".join(chars)}
