# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 10_000


def large_random(rng):
    arr = [rng.int(-10**9, 10**9) for _ in range(N)]
    return {"arr": arr, "k": rng.int(0, 10**9)}


def large_odd(rng):
    # Random values with both limits present, and the largest odd K.
    arr = [rng.int(-10**9, 10**9) for _ in range(N)]
    arr[0] = -10**9
    arr[-1] = 10**9
    return {"arr": arr, "k": 10**9 - 1}


def large_alternating(rng):
    # Extremes alternate, and K is the largest even value.
    arr = [10**9 if i % 2 else -10**9 for i in range(N)]
    return {"arr": arr, "k": 10**9}
