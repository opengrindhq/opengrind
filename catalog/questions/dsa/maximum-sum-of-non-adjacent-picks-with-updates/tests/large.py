"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50000
Q = 50000
VAL = 100000


def random_large(rng):
    nums = [rng.int(-VAL, VAL) for _ in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(-VAL, VAL)] for _ in range(Q)]
    return {"nums": nums, "queries": queries}


def all_max(rng):
    # Every value at the limit, so each answer is large and the sum of answers goes past the modulus.
    nums = [VAL] * N
    queries = [[rng.int(0, N - 1), VAL] for _ in range(Q)]
    return {"nums": nums, "queries": queries}


def rising(rng):
    nums = [-VAL + (2 * VAL * i) // (N - 1) for i in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(-VAL, VAL)] for _ in range(Q)]
    return {"nums": nums, "queries": queries}
