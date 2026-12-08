# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 200000


def mixed_large(rng):
    # Random signs and magnitudes, with K anywhere from 1 to N.
    nums = [rng.int(-10**9, 10**9) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, N)}


def positive_large(rng):
    # Only positive values, and K equal to N: one selection, the whole row.
    nums = [rng.int(1, 10**9) for _ in range(N)]
    return {"nums": nums, "k": N}


def negative_large(rng):
    # Only negative values, with K anywhere from 1 to N.
    nums = [rng.int(-10**9, -1) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, N)}
