"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"s": "".join("01"[rng.int(0, 1)] for _ in range(N))}


def blocky_runs(rng):
    # Runs of 1 to 50 equal characters, alternating between 0 and 1, so there are many trades to compare.
    out = []
    char = "1"
    while len(out) < N:
        out.extend(char * rng.int(1, 50))
        char = "0" if char == "1" else "1"
    return {"s": "".join(out[:N])}


def all_ones(rng):
    return {"s": "1" * N}
