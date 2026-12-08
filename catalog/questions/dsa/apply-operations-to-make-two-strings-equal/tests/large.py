"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_strings(rng):
    s1 = "".join(str(rng.int(0, 1)) for _ in range(N))
    s2 = "".join(str(rng.int(0, 1)) for _ in range(N))
    return {"s1": s1, "s2": s2, "x": rng.int(1, 500)}


def sparse_mismatches(rng):
    # Forty positions are flipped at random, so the mismatches are spread far apart.
    s1 = "".join(str(rng.int(0, 1)) for _ in range(N))
    flipped = set(rng.sample(range(N), 40))
    s2 = "".join(("1" if c == "0" else "0") if i in flipped else c for i, c in enumerate(s1))
    return {"s1": s1, "s2": s2, "x": rng.int(1, 500)}


def far_ends_max(rng):
    # Only the two ends differ and x is at its limit, so the answer is the whole gap, 499.
    return {"s1": "0" * N, "s2": "1" + "0" * (N - 2) + "1", "x": 500}
