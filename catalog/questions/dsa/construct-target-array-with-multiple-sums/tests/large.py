"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 50_000


def all_ones(rng):
    return {"target": [1] * N}


def built_forward(rng):
    # Start from ones and set random positions to the running sum, so the answer is true.
    arr = [1] * N
    total = N
    for _ in range(200):
        if total > 10**9:
            break
        i = rng.int(0, N - 1)
        value = total
        total = total + value - arr[i]
        arr[i] = value
    rng.shuffle(arr)
    return {"target": arr}


def random_values(rng):
    return {"target": [rng.int(1, 10**9) for _ in range(N)]}


def all_at_limit(rng):
    return {"target": [10**9] * N}
