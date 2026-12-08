"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000
LIMIT = 1000


def random_values(rng):
    # A slow random walk, so neighbouring values stay close and the count is large but not zero.
    value = rng.int(1, LIMIT)
    values = []
    for _ in range(N):
        values.append(value)
        value = min(LIMIT, max(1, value + rng.int(-2, 2)))
    return {"nums": values}


def top_values(rng):
    # Every element at the largest allowed value, so the count is huge and needs the modulus.
    return {"nums": [LIMIT] * N}


def zigzag_values(rng):
    # Small and large values alternate, so arr1 must jump up and arr2 must drop at every step.
    return {"nums": [1 if i % 2 == 0 else LIMIT for i in range(N)]}
