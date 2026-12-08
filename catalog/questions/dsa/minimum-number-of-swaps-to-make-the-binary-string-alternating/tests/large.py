"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_balanced(rng):
    bits = ["1"] * (N // 2) + ["0"] * (N // 2)
    rng.shuffle(bits)
    return {"s": "".join(bits)}


def near_alternating(rng):
    bits = ["01"[i % 2] for i in range(N)]
    for _ in range(40):
        i = rng.int(0, N - 1)
        j = rng.int(0, N - 1)
        bits[i], bits[j] = bits[j], bits[i]
    return {"s": "".join(bits)}


def all_ones(rng):
    return {"s": "1" * N}
