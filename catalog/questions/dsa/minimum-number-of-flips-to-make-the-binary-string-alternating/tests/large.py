"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"s": "".join("01"[rng.int(0, 1)] for _ in range(N))}


def all_ones(rng):
    # Every character is 1, so the best target is far from the string at every other position.
    return {"s": "1" * N}


def block_runs(rng):
    # Runs of equal characters with random lengths, so the best rotation starts somewhere in the middle.
    out, bit = [], 0
    while len(out) < N:
        out.extend("01"[bit] * rng.int(1, 40))
        bit ^= 1
    return {"s": "".join(out[:N])}
