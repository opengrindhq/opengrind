"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def unique_head_row(rng):
    # The first letter never appears again, so early cuts fail and a brute force scans far.
    tail = [chr(rng.int(98, 122)) for _ in range(N - 1)]
    return {"s": "a" + "".join(tail)}


def cycle_row(rng):
    # A letter that never repeats, then a steady run of the other 25 letters.
    base = "abcdefghijklmnopqrstuvwxy"
    return {"s": "z" + "".join(base[i % 25] for i in range(N - 1))}


def all_z_row(rng):
    return {"s": "z" * N}
